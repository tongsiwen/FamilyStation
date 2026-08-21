<template>
  <div class="order-container">
    <div class="container-header">
      <h1>📝 我要点菜</h1>
    </div>

    <div class="order-content">
      <!-- Order Form -->
      <div class="order-form-section">
        <el-card>
          <template #header>
            <span>提交点菜需求</span>
          </template>
          <el-form
            ref="orderFormRef"
            :model="orderForm"
            :rules="orderRules"
            label-width="100px"
          >
            <el-form-item label="目标日期" prop="targetDate">
              <el-date-picker
                v-model="orderForm.targetDate"
                type="date"
                placeholder="选择日期"
                style="width: 100%"
                :disabled-date="disabledDate"
              />
            </el-form-item>
            <el-form-item label="哪一餐" prop="mealType">
              <el-radio-group v-model="orderForm.mealType">
                <el-radio value="Breakfast">早餐</el-radio>
                <el-radio value="Lunch">午餐</el-radio>
                <el-radio value="Dinner">晚餐</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="想吃什么" prop="dishName">
              <el-input
                v-model="orderForm.dishName"
                placeholder="请输入你想吃的菜名"
                size="large"
              />
            </el-form-item>
            <el-form-item label="特殊要求" prop="request">
              <el-input
                v-model="orderForm.request"
                type="textarea"
                :rows="3"
                placeholder="如：少盐、不辣、加辣等"
              />
            </el-form-item>
            <el-form-item>
              <el-button
                type="primary"
                size="large"
                :loading="submitting"
                @click="submitOrder"
              >
                提交点菜
              </el-button>
              <el-button size="large" @click="analyzeCurrentDish">
                🧠 AI食材分析
              </el-button>
            </el-form-item>
          </el-form>
        </el-card>

        <!-- Quick Recipes -->
        <el-card class="quick-recipes">
          <template #header>
            <span>快速点菜</span>
          </template>
          <div class="quick-recipe-grid">
            <div
              v-for="recipe in popularRecipes"
              :key="recipe.id"
              class="quick-recipe-item"
              @click="quickOrder(recipe)"
            >
              <div class="recipe-image">
                <el-icon :size="40" color="white"><Document /></el-icon>
              </div>
              <div class="recipe-info">
                <h4>{{ recipe.name }}</h4>
                <p>{{ recipe.description }}</p>
              </div>
            </div>
          </div>
        </el-card>
      </div>

      <!-- My Orders -->
      <div class="my-orders-section">
        <el-card>
          <template #header>
            <span>我的点菜记录</span>
          </template>
          <el-table :data="myOrders" stripe :key="isMobile ? 'mobile' : 'desktop'">
            <el-table-column prop="dishName" label="菜名" :min-width="isMobile ? 110 : undefined">
              <template #default="{ row }">
                <div>{{ row.dishName }}</div>
                <!-- 移动端：要求与驳回原因收纳到菜名下方 -->
                <div v-if="isMobile && row.request" class="table-sub-info">{{ row.request }}</div>
                <div v-if="isMobile && row.rejectReason" class="table-sub-info danger">
                  驳回：{{ row.rejectReason }}
                </div>
              </template>
            </el-table-column>
            <el-table-column prop="mealType" label="餐型" :width="isMobile ? 60 : 80">
              <template #default="{ row }">
                <el-tag size="small" :type="getMealTypeType(row.mealType)">
                  {{ getMealTypeText(row.mealType) }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="targetDate" label="日期" :width="isMobile ? 80 : 100">
              <template #default="{ row }">
                {{ formatDateShort(row.targetDate) }}
              </template>
            </el-table-column>
            <el-table-column v-if="!isMobile" prop="request" label="要求" show-overflow-tooltip />
            <el-table-column prop="status" label="状态" :width="isMobile ? 70 : undefined">
              <template #default="{ row }">
                <el-tag :type="getStatusType(row.status)" :size="isMobile ? 'small' : 'default'">
                  {{ getStatusText(row.status) }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column v-if="!isMobile" prop="rejectReason" label="驳回原因" show-overflow-tooltip>
              <template #default="{ row }">
                <span v-if="row.rejectReason" style="color: #f56c6c; font-size: 12px;">
                  {{ row.rejectReason }}
                </span>
                <span v-else style="color: #999;">—</span>
              </template>
            </el-table-column>
            <el-table-column v-if="!isMobile" prop="orderedAt" label="时间">
              <template #default="{ row }">
                {{ formatDate(row.orderedAt) }}
              </template>
            </el-table-column>
          </el-table>
          <el-empty v-if="myOrders.length === 0" description="暂无点菜记录" />
        </el-card>
      </div>
    </div>

    <!-- AI 食材分析结果弹窗 -->
    <IngredientAnalysisDialog
      v-model="analysisVisible"
      :loading="analysisLoading"
      :analysis="analysisResult"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { useOrderStore } from '@/stores/orderStore'
import { useRecipeStore } from '@/stores/recipeStore'
import { useUserStore } from '@/stores/userStore'
import { aiApi, type DishIngredientAnalysis } from '@/api/ai'
import IngredientAnalysisDialog from '@/components/IngredientAnalysisDialog.vue'
import { useIsMobile } from '@/composables/useIsMobile'

const isMobile = useIsMobile()
const orderStore = useOrderStore()
const recipeStore = useRecipeStore()
const userStore = useUserStore()

const orderFormRef = ref()
const submitting = ref(false)

const orderForm = reactive({
  targetDate: new Date().toISOString().slice(0, 10),
  mealType: 'Dinner',
  dishName: '',
  request: ''
})

const orderRules = {
  targetDate: [
    { required: true, message: '请选择日期', trigger: 'change' }
  ],
  mealType: [
    { required: true, message: '请选择餐型', trigger: 'change' }
  ],
  dishName: [
    { required: true, message: '请输入菜名', trigger: 'blur' }
  ]
}

const popularRecipes = ref<any[]>([])
const myOrders = ref<any[]>([])

const analysisVisible = ref(false)
const analysisLoading = ref(false)
const analysisResult = ref<DishIngredientAnalysis | null>(null)

// 调用 AI 分析菜名所需食材并与库存比对
async function analyzeDish(dishName: string, request: string) {
  analysisVisible.value = true
  analysisLoading.value = true
  analysisResult.value = null
  try {
    analysisResult.value = await aiApi.analyzeDishIngredients({ dishName, request })
    if (analysisResult.value.missingIngredients.length > 0) {
      ElMessage.warning(`注意：${analysisResult.value.summary}`)
    }
  } catch (error) {
    console.error('Analyze dish error:', error)
    ElMessage.error('AI 食材分析失败，请稍后重试')
    analysisVisible.value = false
  } finally {
    analysisLoading.value = false
  }
}

function analyzeCurrentDish() {
  if (!orderForm.dishName.trim()) {
    ElMessage.warning('请先输入想吃的菜名')
    return
  }
  analyzeDish(orderForm.dishName, orderForm.request)
}

function disabledDate(time: Date) {
  return time.getTime() < Date.now() - 8.64e7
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

onMounted(async () => {
  await Promise.all([
    orderStore.fetchOrdersByUser(),
    recipeStore.fetchRecipes({ pageSize: 6 })
  ])
  myOrders.value = orderStore.orders
  popularRecipes.value = recipeStore.recipes.slice(0, 6)
})

function quickOrder(recipe: any) {
  orderForm.dishName = recipe.name
  orderForm.request = ''
  submitOrder()
}

async function submitOrder() {
  try {
    await orderFormRef.value.validate()

    if (!userStore.currentUser) {
      ElMessage.error('请先登录')
      return
    }

    submitting.value = true
    const dishName = orderForm.dishName
    const request = orderForm.request
    await orderStore.createOrder({
      userId: userStore.currentUser.id,
      dishName,
      request,
      mealType: orderForm.mealType,
      targetDate: orderForm.targetDate,
    })

    ElMessage.success('点菜成功！')
    orderForm.dishName = ''
    orderForm.request = ''
    await orderStore.fetchOrdersByUser()
    myOrders.value = orderStore.orders
    // 提交成功后自动分析食材缺口（不阻塞点菜主流程）
    analyzeDish(dishName, request)
  } catch (error) {
    console.error('Submit order error:', error)
  } finally {
    submitting.value = false
  }
}

function getStatusType(status: string) {
  const types: Record<string, 'info' | 'success' | 'warning' | 'danger'> = {
    Pending: 'info',
    Approved: 'success',
    Rejected: 'danger'
  }
  return types[status] || 'info'
}

function getStatusText(status: string) {
  const texts: Record<string, string> = {
    Pending: '待处理',
    Approved: '已通过',
    Rejected: '已拒绝'
  }
  return texts[status] || status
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
</script>

<style scoped>
.order-container {
  max-width: 1200px;
  margin: 0 auto;
}

.container-header {
  margin-bottom: 30px;
}

.container-header h1 {
  font-size: 2rem;
  color: #333;
}

.order-content {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 24px;
}

.order-form-section {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.quick-recipe-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 16px;
}

.quick-recipe-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  background: #f5f7fa;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.3s;
}

.quick-recipe-item:hover {
  background: #e8eaff;
  transform: translateX(5px);
}

.recipe-image {
  width: 60px;
  height: 60px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.recipe-info h4 {
  font-size: 0.95rem;
  margin-bottom: 4px;
  color: #333;
}

.recipe-info p {
  font-size: 0.8rem;
  color: #666;
  line-height: 1.4;
}

@media (max-width: 768px) {
  .order-content {
    grid-template-columns: 1fr;
  }
}
</style>
