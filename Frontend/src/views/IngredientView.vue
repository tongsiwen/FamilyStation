<template>
  <div class="ingredient-container">
    <div class="container-header">
      <h1>🥬 食材管理</h1>
      <el-button
        v-if="userStore.isLoggedIn"
        type="primary"
        @click="showCreateDialog = true"
      >
        <el-icon><Plus /></el-icon>
        添加食材
      </el-button>
    </div>

    <!-- Stats -->
    <div class="stats-grid">
      <el-card class="stat-card">
        <div class="stat-value">{{ ingredientStore.ingredients.length }}</div>
        <div class="stat-label">总食材数</div>
      </el-card>
      <el-card class="stat-card">
        <div class="stat-value" style="color: #f56c6c">{{ ingredientStore.lowStockIngredients.length }}</div>
        <div class="stat-label">库存不足</div>
      </el-card>
      <el-card class="stat-card">
        <div class="stat-value" style="color: #67c23a">
          {{ ingredientStore.ingredients.filter(i => i.isActive).length }}
        </div>
        <div class="stat-label">可用食材</div>
      </el-card>
    </div>

    <!-- Filter -->
    <div class="filter-bar">
      <el-radio-group v-model="filterCategory" @change="handleFilter">
        <el-radio-button label="">全部</el-radio-button>
        <el-radio-button
          v-for="cat in categories"
          :key="cat"
          :label="cat"
        >{{ cat }}</el-radio-button>
      </el-radio-group>
    </div>

    <!-- Ingredient Table -->
    <el-card>
      <el-table :data="filteredIngredients" stripe v-loading="ingredientStore.loading" :key="isMobile ? 'mobile' : 'desktop'">
        <el-table-column prop="name" label="名称" :min-width="isMobile ? 90 : undefined">
          <template #default="{ row }">
            <div>{{ row.name }}</div>
            <!-- 移动端：分类收纳到名称下方 -->
            <div v-if="isMobile" class="table-sub-info">{{ row.category }}</div>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="category" label="分类" width="120">
          <template #default="{ row }">
            <el-tag>{{ row.category }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="description" label="描述" show-overflow-tooltip />
        <el-table-column prop="stockQuantity" label="库存" :width="isMobile ? 60 : 100">
          <template #default="{ row }">
            <el-tag :type="getStockType(row.stockQuantity)">
              {{ row.stockQuantity }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="expiryDate" label="过期日期" width="120">
          <template #default="{ row }">
            {{ row.expiryDate ? formatDate(row.expiryDate) : '无' }}
          </template>
        </el-table-column>
        <el-table-column label="状态" :width="isMobile ? 60 : 100">
          <template #default="{ row }">
            <el-tag :type="row.isActive ? 'success' : 'info'" :size="isMobile ? 'small' : 'default'">
              {{ row.isActive ? '可用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" :width="isMobile ? 90 : 180" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="editIngredient(row)">
              编辑
            </el-button>
            <el-button
              v-if="userStore.isLoggedIn"
              type="danger"
              link
              size="small"
              @click="deleteIngredient(row)"
            >
              删除
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- Create/Edit Dialog -->
    <el-dialog
      v-model="showCreateDialog"
      :title="editingIngredient ? '编辑食材' : '添加食材'"
      width="500px"
      destroy-on-close
    >
      <el-form
        ref="ingredientFormRef"
        :model="ingredientForm"
        :rules="ingredientRules"
        label-width="100px"
      >
        <el-form-item label="名称" prop="name">
          <el-input v-model="ingredientForm.name" placeholder="请输入食材名称" />
        </el-form-item>
        <el-form-item label="分类" prop="category">
          <el-select v-model="ingredientForm.category" placeholder="请选择分类" style="width: 100%">
            <el-option label="蔬菜" value="蔬菜" />
            <el-option label="肉类" value="肉类" />
            <el-option label="海鲜" value="海鲜" />
            <el-option label="蛋类" value="蛋类" />
            <el-option label="豆制品" value="豆制品" />
            <el-option label="调味品" value="调味品" />
            <el-option label="其他" value="其他" />
          </el-select>
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="ingredientForm.description" placeholder="请输入描述" />
        </el-form-item>
        <el-form-item label="库存" prop="stockQuantity">
          <el-input-number
            v-model="ingredientForm.stockQuantity"
            :min="0"
            :max="999"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="过期日期">
          <el-date-picker
            v-model="ingredientForm.expiryDate"
            type="date"
            placeholder="选择日期"
            style="width: 100%"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCreateDialog = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="saveIngredient">
          保存
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { useIngredientStore } from '@/stores/ingredientStore'
import { useUserStore } from '@/stores/userStore'
import { useIsMobile } from '@/composables/useIsMobile'

const isMobile = useIsMobile()
const ingredientStore = useIngredientStore()
const userStore = useUserStore()

const filterCategory = ref('')
const showCreateDialog = ref(false)
const editingIngredient = ref<any>(null)
const ingredientFormRef = ref()
const saving = ref(false)

const categories = ['蔬菜', '肉类', '海鲜', '蛋类', '豆制品', '调味品', '其他']

const ingredientForm = reactive({
  name: '',
  category: '',
  description: '',
  stockQuantity: 0,
  expiryDate: undefined as string | undefined,
  isActive: true
})

const ingredientRules = {
  name: [{ required: true, message: '请输入食材名称', trigger: 'blur' }],
  category: [{ required: true, message: '请选择分类', trigger: 'change' }],
  stockQuantity: [{ required: true, message: '请输入库存数量', trigger: 'blur' }]
}

const filteredIngredients = computed(() => {
  if (!filterCategory.value) {
    return ingredientStore.ingredients
  }
  return ingredientStore.ingredients.filter(i => i.category === filterCategory.value)
})

onMounted(async () => {
  await Promise.all([
    ingredientStore.fetchIngredients(),
    ingredientStore.fetchLowStock()
  ])
})

function handleFilter() {
  // Filter is handled by computed property
}

function editIngredient(ingredient: any) {
  editingIngredient.value = ingredient
  ingredientForm.name = ingredient.name
  ingredientForm.category = ingredient.category
  ingredientForm.description = ingredient.description || ''
  ingredientForm.stockQuantity = ingredient.stockQuantity
  ingredientForm.expiryDate = ingredient.expiryDate ?? undefined
  ingredientForm.isActive = ingredient.isActive ?? true
  showCreateDialog.value = true
}

async function deleteIngredient(ingredient: any) {
  try {
    await ElMessageBox.confirm(
      `确定要删除食材「${ingredient.name}」吗？`,
      '删除确认',
      { type: 'warning' }
    )
    await ingredientStore.deleteIngredient(ingredient.id)
    ElMessage.success('删除成功')
    await ingredientStore.fetchIngredients()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('Delete ingredient error:', error)
    }
  }
}

async function saveIngredient() {
  try {
    await ingredientFormRef.value.validate()
    saving.value = true

    if (editingIngredient.value) {
      await ingredientStore.updateIngredient(editingIngredient.value.id, ingredientForm)
      ElMessage.success('更新成功')
    } else {
      await ingredientStore.createIngredient(ingredientForm)
      ElMessage.success('添加成功')
    }

    showCreateDialog.value = false
    resetForm()
    await ingredientStore.fetchIngredients()
  } catch (error) {
    console.error('Save ingredient error:', error)
  } finally {
    saving.value = false
  }
}

function resetForm() {
  ingredientForm.name = ''
  ingredientForm.category = ''
  ingredientForm.description = ''
  ingredientForm.stockQuantity = 0
  ingredientForm.expiryDate = undefined
  ingredientForm.isActive = true
  editingIngredient.value = null
}

function getStockType(quantity: number) {
  if (quantity === 0) return 'danger'
  if (quantity <= 5) return 'warning'
  return 'success'
}

function formatDate(date: string) {
  return new Date(date).toLocaleDateString('zh-CN')
}
</script>

<style scoped>
.ingredient-container {
  max-width: 1200px;
  margin: 0 auto;
}

.container-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
}

.container-header h1 {
  font-size: 2rem;
  color: #333;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
  margin-bottom: 30px;
}

.stat-card {
  text-align: center;
  padding: 20px;
}

.stat-value {
  font-size: 2.5rem;
  font-weight: bold;
  color: #667eea;
}

.stat-label {
  color: #666;
  margin-top: 8px;
}

.filter-bar {
  margin-bottom: 20px;
}

@media (max-width: 768px) {
  .container-header h1 {
    font-size: 1.5rem;
  }

  .stats-grid {
    gap: 10px;
    margin-bottom: 20px;
  }

  .stat-card {
    padding: 12px 8px;
  }

  .stat-value {
    font-size: 1.5rem;
  }

  .stat-label {
    font-size: 0.75rem;
    margin-top: 4px;
  }

  .filter-bar {
    overflow-x: auto;
  }
}
</style>
