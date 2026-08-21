<template>
  <div class="recipe-container">
    <div class="container-header">
      <h1>🍽️ 菜谱库</h1>
      <el-button
        v-if="userStore.isLoggedIn"
        type="primary"
        @click="showCreateDialog = true"
      >
        <el-icon><Plus /></el-icon>
        添加菜谱
      </el-button>
    </div>

    <!-- Filter -->
    <div class="filter-bar">
      <el-select
        v-model="filterCategory"
        placeholder="选择分类"
        clearable
        @change="handleFilter"
      >
        <el-option
          v-for="cat in categories"
          :key="cat"
          :label="cat"
          :value="cat"
        />
      </el-select>
      <el-input
        v-model="searchKeyword"
        placeholder="搜索菜谱..."
        clearable
        @input="handleSearch"
      >
        <template #prefix>
          <el-icon><Search /></el-icon>
        </template>
      </el-input>
    </div>

    <!-- Recipe Grid -->
    <div v-loading="recipeStore.loading" class="recipe-grid">
      <div
        v-for="recipe in filteredRecipes"
        :key="recipe.id"
        class="recipe-card card-hover"
        @click="viewRecipe(recipe)"
      >
        <div class="recipe-card-image">
          <img v-if="recipe.imageUrl" :src="recipe.imageUrl" :alt="recipe.name" class="recipe-img" />
          <el-icon v-else :size="60" color="white"><Document /></el-icon>
          <el-tag
            v-if="recipe.isFavorite"
            type="danger"
            class="favorite-tag"
          >
            <el-icon><Star /></el-icon>
            收藏
          </el-tag>
        </div>
        <div class="recipe-card-content">
          <h3>{{ recipe.name }}</h3>
          <p class="recipe-desc">{{ recipe.description }}</p>
          <div class="recipe-meta">
            <el-tag size="small" type="info">{{ recipe.category }}</el-tag>
            <span class="meta-item">
              <el-icon><Clock /></el-icon>
              {{ recipe.preparationTime }}分钟
            </span>
            <span class="meta-item">
              <el-icon><User /></el-icon>
              {{ recipe.servings }}人
            </span>
            <el-tag
              :type="getDifficultyType(recipe.difficulty)"
              size="small"
            >
              {{ recipe.difficulty }}
            </el-tag>
          </div>
          <div class="recipe-actions" v-if="userStore.isLoggedIn">
            <el-button
              :type="recipe.isFavorite ? 'danger' : 'default'"
              size="small"
              round
              @click.stop="toggleFavorite(recipe)"
            >
              <el-icon><Star /></el-icon>
              {{ recipe.isFavorite ? '已收藏' : '收藏' }}
            </el-button>
            <el-button
              size="small"
              round
              @click.stop="openEdit(recipe)"
            >
              <el-icon><Edit /></el-icon>
              编辑
            </el-button>
            <el-button
              type="danger"
              plain
              size="small"
              round
              @click.stop="handleDelete(recipe)"
            >
              <el-icon><Delete /></el-icon>
              删除
            </el-button>
          </div>
        </div>
      </div>
    </div>

    <el-empty v-if="!recipeStore.loading && filteredRecipes.length === 0" description="暂无菜谱" />

    <!-- Recipe Detail Dialog -->
    <el-dialog v-model="showDetailDialog" :title="detailRecipe?.name" width="600px" destroy-on-close>
      <div v-if="detailRecipe" class="recipe-detail">
        <img v-if="detailRecipe.imageUrl" :src="detailRecipe.imageUrl" :alt="detailRecipe.name" class="detail-image" />
        <div class="detail-header">
          <div class="detail-meta">
            <el-tag type="info">{{ detailRecipe.category }}</el-tag>
            <span class="detail-item"><el-icon><Clock /></el-icon> {{ detailRecipe.preparationTime }} 分钟</span>
            <span class="detail-item"><el-icon><User /></el-icon> {{ detailRecipe.servings }} 人份</span>
            <el-tag :type="getDifficultyType(detailRecipe.difficulty)" size="small">{{ detailRecipe.difficulty === 'Easy' ? '简单' : detailRecipe.difficulty === 'Medium' ? '中等' : '困难' }}</el-tag>
          </div>
          <el-button :type="detailRecipe.isFavorite ? 'danger' : 'default'" size="small" @click.stop="toggleFavorite(detailRecipe)">
            <el-icon><Star /></el-icon>
            {{ detailRecipe.isFavorite ? '已收藏' : '收藏' }}
          </el-button>
        </div>
        <el-divider />
        <div class="detail-section">
          <h4>📝 描述</h4>
          <p>{{ detailRecipe.description }}</p>
        </div>
        <div class="detail-section">
          <h4>👨‍🍳 烹饪步骤</h4>
          <div class="instructions" v-html="formatInstructions(detailRecipe.instructions)"></div>
        </div>
        <div class="detail-section" v-if="detailRecipe.recipeIngredients?.length">
          <h4>🥕 所需食材</h4>
          <el-tag v-for="item in detailRecipe.recipeIngredients" :key="item.ingredientId" class="ingredient-tag" type="info">
            {{ item.ingredient?.name || '未知食材' }} · {{ item.quantity }}{{ item.unit || '' }}
          </el-tag>
        </div>
      </div>
      <template #footer>
        <el-button @click="showDetailDialog = false">关闭</el-button>
        <el-button type="primary" @click="showDetailDialog = false">知道了</el-button>
      </template>
    </el-dialog>

    <!-- Create/Edit Recipe Dialog -->
    <el-dialog
      v-model="showCreateDialog"
      :title="editingRecipe ? '编辑菜谱' : '添加菜谱'"
      width="700px"
      destroy-on-close
    >
      <el-form
        ref="recipeFormRef"
        :model="recipeForm"
        :rules="recipeRules"
        label-width="100px"
      >
        <el-form-item label="菜谱名称" prop="name">
          <el-input v-model="recipeForm.name" placeholder="请输入菜谱名称" />
        </el-form-item>
        <el-form-item label="分类" prop="category">
          <el-select v-model="recipeForm.category" placeholder="请选择分类" style="width: 100%">
            <el-option label="快手菜" value="快手菜" />
            <el-option label="硬菜" value="硬菜" />
            <el-option label="汤品" value="汤品" />
            <el-option label="主食" value="主食" />
            <el-option label="小吃" value="小吃" />
            <el-option label="其他" value="其他" />
          </el-select>
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input
            v-model="recipeForm.description"
            type="textarea"
            :rows="2"
            placeholder="请输入菜谱描述"
          />
        </el-form-item>
        <el-form-item label="菜谱图片">
          <el-upload
            class="recipe-uploader"
            v-loading="uploading"
            :show-file-list="false"
            accept="image/*"
            :http-request="handleImageUpload"
          >
            <img v-if="recipeForm.imageUrl" :src="recipeForm.imageUrl" class="upload-preview" />
            <div v-else class="upload-placeholder">
              <el-icon :size="24"><Plus /></el-icon>
              <span>上传图片（可选）</span>
            </div>
          </el-upload>
          <el-button
            v-if="recipeForm.imageUrl"
            link
            type="danger"
            @click="recipeForm.imageUrl = ''"
          >
            移除图片
          </el-button>
        </el-form-item>
        <el-form-item label="烹饪步骤" prop="instructions">
          <el-input
            v-model="recipeForm.instructions"
            type="textarea"
            :rows="5"
            placeholder="请输入烹饪步骤"
          />
        </el-form-item>
        <el-row :gutter="16">
          <el-col :span="8">
            <el-form-item label="准备时间">
              <el-input-number
                v-model="recipeForm.preparationTime"
                :min="1"
                :max="300"
                style="width: 100%"
              />
              <span class="form-tip">分钟</span>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="难度">
              <el-select v-model="recipeForm.difficulty" style="width: 100%">
                <el-option label="简单" value="Easy" />
                <el-option label="中等" value="Medium" />
                <el-option label="困难" value="Hard" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="份量">
              <el-input-number
                v-model="recipeForm.servings"
                :min="1"
                :max="20"
                style="width: 100%"
              />
              <span class="form-tip">人份</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label="食材">
          <div v-for="(item, index) in recipeForm.ingredients" :key="index" class="ingredient-item">
            <el-select
              v-model="item.ingredientId"
              placeholder="选择食材"
              style="width: 40%"
            >
              <el-option
                v-for="ing in ingredientStore.ingredients"
                :key="ing.id"
                :label="ing.name"
                :value="ing.id"
              />
            </el-select>
            <el-input
              v-model="item.quantity"
              placeholder="数量"
              style="width: 25%"
            />
            <el-input
              v-model="item.unit"
              placeholder="单位"
              style="width: 20%"
            />
            <el-button
              type="danger"
              :icon="Delete"
              circle
              @click="removeIngredient(index)"
            />
          </div>
          <el-button
            type="dashed"
            icon="Plus"
            @click="addIngredient"
            style="width: 100%; margin-top: 10px"
          >
            添加食材
          </el-button>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCreateDialog = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="saveRecipe">
          保存
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Delete, Search, Clock, User, Star, Edit } from '@element-plus/icons-vue'
import { useRecipeStore } from '@/stores/recipeStore'
import { useIngredientStore } from '@/stores/ingredientStore'
import { useUserStore } from '@/stores/userStore'
import { recipeApi } from '@/api/recipe'

const recipeStore = useRecipeStore()
const ingredientStore = useIngredientStore()
const userStore = useUserStore()

const filterCategory = ref('')
const searchKeyword = ref('')
const showCreateDialog = ref(false)
const showDetailDialog = ref(false)
const detailRecipe = ref<any>(null)
const editingRecipe = ref<any>(null)
const recipeFormRef = ref()
const saving = ref(false)
const uploading = ref(false)

const categories = ['快手菜', '硬菜', '汤品', '主食', '小吃', '其他']

const recipeForm = reactive({
  name: '',
  description: '',
  instructions: '',
  preparationTime: 30,
  difficulty: 'Medium',
  servings: 2,
  category: '其他',
  imageUrl: '',
  ingredients: [] as any[]
})

const recipeRules = {
  name: [{ required: true, message: '请输入菜谱名称', trigger: 'blur' }],
  category: [{ required: true, message: '请选择分类', trigger: 'change' }],
  description: [{ required: true, message: '请输入描述', trigger: 'blur' }],
  instructions: [{ required: true, message: '请输入烹饪步骤', trigger: 'blur' }]
}

const filteredRecipes = computed(() => {
  let recipes = recipeStore.recipes

  if (filterCategory.value) {
    recipes = recipes.filter(r => r.category === filterCategory.value)
  }

  if (searchKeyword.value) {
    const keyword = searchKeyword.value.toLowerCase()
    recipes = recipes.filter(r =>
      r.name.toLowerCase().includes(keyword) ||
      r.description.toLowerCase().includes(keyword)
    )
  }

  return recipes
})

onMounted(async () => {
  await Promise.all([
    recipeStore.fetchRecipes(),
    ingredientStore.fetchIngredients()
  ])
})

function handleFilter() {
  // Filter is handled by computed property
}

function handleSearch() {
  // Search is handled by computed property
}

function viewRecipe(recipe: any) {
  detailRecipe.value = recipe
  showDetailDialog.value = true
}

function formatInstructions(instructions: string) {
  return instructions.split('\n').map(line => `<p>${line}</p>`).join('')
}

function toggleFavorite(recipe: any) {
  recipeStore.toggleFavorite(recipe.id).then(() => {
    ElMessage.success(recipe.isFavorite ? '已取消收藏' : '已收藏')
  })
}

function openEdit(recipe: any) {
  editingRecipe.value = recipe
  recipeForm.name = recipe.name
  recipeForm.description = recipe.description
  recipeForm.instructions = recipe.instructions
  recipeForm.preparationTime = recipe.preparationTime
  recipeForm.difficulty = recipe.difficulty
  recipeForm.servings = recipe.servings
  recipeForm.category = recipe.category
  recipeForm.imageUrl = recipe.imageUrl || ''
  recipeForm.ingredients = (recipe.recipeIngredients || []).map((ri: any) => ({
    ingredientId: ri.ingredientId,
    quantity: ri.quantity,
    unit: ri.unit || ''
  }))
  showCreateDialog.value = true
}

async function handleDelete(recipe: any) {
  try {
    await ElMessageBox.confirm(
      `确定要删除菜谱「${recipe.name}」吗？此操作不可恢复。`,
      '删除确认',
      {
        confirmButtonText: '删除',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )
    await recipeStore.deleteRecipe(recipe.id)
    ElMessage.success('菜谱已删除')
    await recipeStore.fetchRecipes()
  } catch (error) {
    // 用户取消删除时 ElMessageBox 会 reject 'cancel'，直接忽略
    if (error !== 'cancel') {
      console.error('Delete recipe error:', error)
    }
  }
}

function getDifficultyType(difficulty: string) {
  const types: Record<string, 'success' | 'warning' | 'danger'> = {
    Easy: 'success',
    Medium: 'warning',
    Hard: 'danger'
  }
  return types[difficulty] || 'info'
}

function addIngredient() {
  recipeForm.ingredients.push({
    ingredientId: null,
    quantity: '',
    unit: ''
  })
}

function removeIngredient(index: number) {
  recipeForm.ingredients.splice(index, 1)
}

async function handleImageUpload(options: { file: File }) {
  if (options.file.size > 5 * 1024 * 1024) {
    ElMessage.warning('图片大小不能超过 5MB')
    return
  }
  uploading.value = true
  try {
    const { url } = await recipeApi.uploadImage(options.file)
    recipeForm.imageUrl = url
    ElMessage.success('图片上传成功')
  } catch (error) {
    console.error('Upload image error:', error)
  } finally {
    uploading.value = false
  }
}

function resetForm() {
  recipeForm.name = ''
  recipeForm.description = ''
  recipeForm.instructions = ''
  recipeForm.preparationTime = 30
  recipeForm.difficulty = 'Medium'
  recipeForm.servings = 2
  recipeForm.category = '其他'
  recipeForm.imageUrl = ''
  recipeForm.ingredients = []
  editingRecipe.value = null
}

async function saveRecipe() {
  try {
    await recipeFormRef.value.validate()
    saving.value = true

    if (editingRecipe.value) {
      await recipeStore.updateRecipe(editingRecipe.value.id, recipeForm)
      ElMessage.success('菜谱更新成功')
    } else {
      await recipeStore.createRecipe(recipeForm)
      ElMessage.success('菜谱添加成功')
    }

    showCreateDialog.value = false
    resetForm()
    await recipeStore.fetchRecipes()
  } catch (error) {
    console.error('Save recipe error:', error)
  } finally {
    saving.value = false
  }
}
</script>

<style scoped>
.recipe-container {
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

.filter-bar {
  display: flex;
  gap: 16px;
  margin-bottom: 30px;
}

.filter-bar .el-select {
  width: 150px;
}

.filter-bar .el-input {
  flex: 1;
}

.recipe-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 24px;
}

.recipe-card {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  cursor: pointer;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

.recipe-card-image {
  height: 160px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
}

.favorite-tag {
  position: absolute;
  top: 10px;
  right: 10px;
}

.recipe-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.recipe-uploader :deep(.el-upload) {
  display: block;
}

.upload-preview {
  width: 148px;
  height: 148px;
  object-fit: cover;
  border-radius: 8px;
  display: block;
}

.upload-placeholder {
  width: 148px;
  height: 148px;
  border: 1px dashed #d9d9d9;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  color: #8c939d;
  transition: border-color 0.3s, color 0.3s;
}

.upload-placeholder:hover {
  border-color: #409eff;
  color: #409eff;
}

.recipe-card-content {
  padding: 20px;
}

.recipe-card-content h3 {
  font-size: 1.2rem;
  margin-bottom: 8px;
  color: #333;
}

.recipe-desc {
  color: #666;
  font-size: 0.9rem;
  margin-bottom: 12px;
  line-height: 1.5;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.recipe-meta {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 12px;
}

.meta-item {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 0.85rem;
  color: #666;
}

.recipe-actions {
  margin-top: 12px;
}

.form-tip {
  margin-left: 8px;
  color: #666;
  font-size: 0.9rem;
}

.ingredient-item {
  display: flex;
  gap: 10px;
  margin-bottom: 10px;
  align-items: center;
}

.recipe-detail {
  max-height: 60vh;
  overflow-y: auto;
}

.detail-image {
  width: 100%;
  max-height: 280px;
  object-fit: cover;
  border-radius: 8px;
  margin-bottom: 16px;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.detail-meta {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
}

.detail-item {
  display: flex;
  align-items: center;
  gap: 4px;
  color: #666;
  font-size: 0.9rem;
}

.detail-section {
  margin-bottom: 20px;
}

.detail-section h4 {
  margin-bottom: 8px;
  color: #333;
  font-size: 1rem;
}

.detail-section p {
  color: #555;
  line-height: 1.6;
}

.instructions p {
  color: #555;
  line-height: 1.8;
  margin-bottom: 4px;
}

.ingredient-tag {
  margin: 4px 6px 4px 0;
}

@media (max-width: 768px) {
  .container-header h1 {
    font-size: 1.5rem;
  }

  .filter-bar {
    flex-direction: column;
    gap: 10px;
  }

  .filter-bar .el-select {
    width: 100%;
  }

  .recipe-grid {
    gap: 16px;
  }

  .recipe-actions {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
  }

  .ingredient-item {
    flex-wrap: wrap;
  }

  .ingredient-item .el-select {
    width: 100% !important;
  }

  .ingredient-item .el-input {
    width: 45% !important;
  }
}
</style>
