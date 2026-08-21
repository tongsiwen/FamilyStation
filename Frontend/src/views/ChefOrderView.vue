<template>
  <div class="chef-container">
    <div class="container-header">
      <h1>🍳 待办订单</h1>
      <p>查看和管理所有待处理的点菜订单</p>
    </div>

    <el-card class="orders-card">
      <template #header>
        <div class="card-header">
          <span>待处理订单</span>
          <el-badge :value="pendingOrders.length" :hidden="pendingOrders.length === 0" />
        </div>
      </template>

      <el-table :data="pendingOrders" stripe v-loading="loading" :key="isMobile ? 'mobile' : 'desktop'">
        <el-table-column v-if="!isMobile" prop="id" label="ID" width="60" />
        <el-table-column v-if="!isMobile" prop="user.displayName" label="点菜人" width="100" />
        <el-table-column v-if="!isMobile" prop="mealType" label="餐型" width="80">
          <template #default="{ row }">
            <el-tag :type="getMealTypeType(row.mealType)" size="small">
              {{ getMealTypeText(row.mealType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="targetDate" label="目标日期" :width="isMobile ? 85 : 110">
          <template #default="{ row }">
            {{ formatDateShort(row.targetDate) }}
          </template>
        </el-table-column>
        <el-table-column prop="dishName" label="菜名" :min-width="isMobile ? 110 : 130">
          <template #default="{ row }">
            <div>{{ row.dishName }}</div>
            <!-- 移动端：点菜人/餐型/特殊要求收纳到菜名下方 -->
            <div v-if="isMobile" class="table-sub-info">
              {{ row.user?.displayName }} · {{ getMealTypeText(row.mealType) }}
              <template v-if="row.request"> · {{ row.request }}</template>
            </div>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="request" label="特殊要求" min-width="130">
          <template #default="{ row }">
            <span v-if="row.request" style="color: #666;">{{ row.request }}</span>
            <span v-else style="color: #bbb;">无</span>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="orderedAt" label="提交时间" width="140">
          <template #default="{ row }">
            {{ formatDate(row.orderedAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" :width="isMobile ? 90 : 260" fixed="right">
          <template #default="{ row }">
            <!-- 移动端：操作收纳进下拉菜单 -->
            <el-dropdown v-if="isMobile" @command="(command: string) => handleMobileCommand(row, command)">
              <el-button size="small" type="primary" :loading="analyzingId === row.id">
                操作<el-icon class="el-icon--right"><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item command="analyze">🧠 分析食材</el-dropdown-item>
                  <el-dropdown-item command="approve">✅ 通过</el-dropdown-item>
                  <el-dropdown-item command="reject">❌ 驳回</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>

            <!-- 桌面端：保持原有按钮布局 -->
            <template v-else>
              <el-button size="small" @click="analyzeOrder(row)" :loading="analyzingId === row.id">
                <el-icon><MagicStick /></el-icon> 分析食材
              </el-button>
              <el-button size="small" type="success" @click="handleApprove(row)">
                <el-icon><Check /></el-icon> 通过
              </el-button>
              <el-button size="small" type="danger" @click="openRejectDialog(row)">
                <el-icon><Close /></el-icon> 驳回
              </el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>

      <el-empty v-if="!loading && pendingOrders.length === 0" description="暂无待处理订单" />
    </el-card>

    <!-- Reject Dialog -->
    <el-dialog v-model="rejectDialogVisible" title="驳回订单" width="450px">
      <el-alert
        type="warning"
        :title="`确定要驳回 ${selectedOrder?.dishName} 吗？`"
        show-icon
        style="margin-bottom: 16px;"
      />
      <el-form label-width="80px">
        <el-form-item label="驳回原因">
          <el-input
            v-model="rejectReason"
            type="textarea"
            :rows="3"
            placeholder="请输入驳回原因（选填）"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="rejectDialogVisible = false">取消</el-button>
        <el-button type="danger" @click="handleReject" :loading="updating">
          确认驳回
        </el-button>
      </template>
    </el-dialog>

    <!-- Approve Success Dialog -->
    <el-dialog v-model="approveDialogVisible" title="操作成功" width="350px" :close-on-click-modal="false">
      <el-result icon="success" :title="approveMessage" />
      <template #footer>
        <el-button type="primary" @click="approveDialogVisible = false">确定</el-button>
      </template>
    </el-dialog>

    <!-- AI 食材分析结果弹窗 -->
    <IngredientAnalysisDialog
      v-model="analysisVisible"
      :loading="analysisLoading"
      :analysis="analysisResult"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { ArrowDown, Check, Close, MagicStick } from '@element-plus/icons-vue'
import { useOrderStore } from '@/stores/orderStore'
import { aiApi, type DishIngredientAnalysis } from '@/api/ai'
import IngredientAnalysisDialog from '@/components/IngredientAnalysisDialog.vue'
import { useIsMobile } from '@/composables/useIsMobile'

const isMobile = useIsMobile()
const orderStore = useOrderStore()
const pendingOrders = ref(orderStore.pendingOrders)
const loading = ref(false)
const updating = ref(false)

const rejectDialogVisible = ref(false)
const approveDialogVisible = ref(false)
const approveMessage = ref('')
const selectedOrder = ref<any>(null)
const rejectReason = ref('')

const analyzingId = ref<number | null>(null)
const analysisVisible = ref(false)
const analysisLoading = ref(false)
const analysisResult = ref<DishIngredientAnalysis | null>(null)

// 分析订单菜名所需食材并与库存比对，提示可能缺少的食材
async function analyzeOrder(order: any) {
  analyzingId.value = order.id
  analysisVisible.value = true
  analysisLoading.value = true
  analysisResult.value = null
  try {
    analysisResult.value = await aiApi.analyzeDishIngredients({
      dishName: order.dishName,
      request: order.request
    })
  } catch (error) {
    console.error('Analyze dish error:', error)
    ElMessage.error('AI 食材分析失败，请稍后重试')
    analysisVisible.value = false
  } finally {
    analysisLoading.value = false
    analyzingId.value = null
  }
}

async function fetchPending() {
  loading.value = true
  try {
    pendingOrders.value = await orderStore.fetchPendingOrders()
  } finally {
    loading.value = false
  }
}

// 移动端下拉菜单命令分发：分析食材 / 通过 / 驳回
function handleMobileCommand(order: any, command: string) {
  if (command === 'analyze') {
    analyzeOrder(order)
  } else if (command === 'approve') {
    handleApprove(order)
  } else if (command === 'reject') {
    openRejectDialog(order)
  }
}

function handleApprove(order: any) {
  updating.value = true
  orderStore.updateOrderStatus(order.id, { status: 'Approved' })
    .then(() => {
      approveMessage.value = `已通过 ${order.dishName}`
      approveDialogVisible.value = true
      ElMessage.success('订单已通过')
      fetchPending()
    })
    .catch(() => {
      ElMessage.error('操作失败')
    })
    .finally(() => {
      updating.value = false
    })
}

function openRejectDialog(order: any) {
  selectedOrder.value = order
  rejectReason.value = ''
  rejectDialogVisible.value = true
}

function handleReject() {
  if (!selectedOrder.value) return
  updating.value = true
  orderStore.updateOrderStatus(selectedOrder.value.id, {
    status: 'Rejected',
    rejectReason: rejectReason.value || undefined
  })
    .then(() => {
      rejectDialogVisible.value = false
      ElMessage.success('订单已驳回')
      fetchPending()
    })
    .catch(() => {
      ElMessage.error('操作失败')
    })
    .finally(() => {
      updating.value = false
    })
}

function formatDate(date: string) {
  return new Date(date).toLocaleString('zh-CN', {
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

function formatDateShort(date: string) {
  return new Date(date).toLocaleDateString('zh-CN', {
    month: '2-digit',
    day: '2-digit'
  })
}

function getMealTypeType(type: string) {
  const types: Record<string, 'success' | 'warning' | 'info'> = {
    Breakfast: 'success',
    Lunch: 'warning',
    Dinner: 'info'
  }
  return types[type] || 'info'
}

function getMealTypeText(type: string) {
  const texts: Record<string, string> = {
    Breakfast: '早餐',
    Lunch: '午餐',
    Dinner: '晚餐'
  }
  return texts[type] || type
}

onMounted(() => {
  fetchPending()
})
</script>

<style scoped>
.chef-container {
  max-width: 1200px;
  margin: 0 auto;
}

.container-header {
  margin-bottom: 30px;
}

.container-header h1 {
  font-size: 2rem;
  color: #333;
  margin-bottom: 8px;
}

.container-header p {
  color: #666;
  font-size: 1rem;
}

.orders-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
</style>
