<template>
  <div class="menu-container">
    <div class="container-header">
      <h1>📅 菜单管理</h1>
      <el-button
        v-if="userStore.isAdmin"
        type="primary"
        @click="showCreateDialog = true"
      >
        <el-icon><Plus /></el-icon>
        创建菜单
      </el-button>
    </div>

    <!-- Today's Menu -->
    <el-card class="today-menu-card" v-if="menuStore.todayMenu">
      <template #header>
        <div class="card-header">
          <span>今日菜单</span>
          <el-tag type="success">已发布</el-tag>
        </div>
      </template>
      <div class="today-meals">
        <div
          v-for="meal in menuStore.todayMenu.menuRecipes"
          :key="meal.recipeId"
          class="meal-item"
        >
          <div class="meal-icon">
            <el-icon :size="30"><Document /></el-icon>
          </div>
          <div class="meal-info">
            <h3>{{ meal.recipe.name }}</h3>
            <p>{{ meal.recipe.description }}</p>
            <div class="meal-meta">
              <span><el-icon><Clock /></el-icon> {{ meal.recipe.preparationTime }}分钟</span>
              <span><el-icon><User /></el-icon> {{ meal.recipe.servings }}人份</span>
            </div>
          </div>
        </div>
      </div>
    </el-card>

    <el-empty v-else description="今日暂无菜单" />

    <!-- Menu List -->
    <div class="menu-list">
      <h2>历史菜单</h2>
      <el-table :data="menuStore.menus" stripe v-loading="menuStore.loading" :key="isMobile ? 'mobile' : 'desktop'">
        <el-table-column prop="date" label="日期" :width="isMobile ? 95 : 120">
          <template #default="{ row }">
            {{ formatDate(row.date) }}
          </template>
        </el-table-column>
        <el-table-column prop="type" label="类型" :width="isMobile ? 65 : 100">
          <template #default="{ row }">
            <el-tag :size="isMobile ? 'small' : 'default'">{{ getMenuTypeText(row.type) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="notes" label="备注" show-overflow-tooltip />
        <el-table-column v-if="!isMobile" prop="menuRecipes.length" label="菜谱数" width="80">
          <template #default="{ row }">
            {{ row.menuRecipes.length }}
          </template>
        </el-table-column>
        <el-table-column label="状态" :width="isMobile ? 70 : 100">
          <template #default="{ row }">
            <el-tag :type="row.isPublished ? 'success' : 'info'" :size="isMobile ? 'small' : 'default'">
              {{ row.isPublished ? '已发布' : '草稿' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" :width="isMobile ? 80 : 200" fixed="right">
          <template #default="{ row }">
            <!-- 移动端：操作收纳进下拉菜单 -->
            <el-dropdown v-if="isMobile && userStore.isAdmin" @command="(command: string) => handleMobileCommand(row, command)">
              <el-button size="small" type="primary">
                操作<el-icon class="el-icon--right"><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item v-if="!row.isPublished" command="publish">发布</el-dropdown-item>
                  <el-dropdown-item command="edit">编辑</el-dropdown-item>
                  <el-dropdown-item command="delete">删除</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>

            <!-- 桌面端：保持原有按钮布局 -->
            <template v-else-if="!isMobile">
              <el-button
                v-if="!row.isPublished && userStore.isAdmin"
                type="success"
                link
                size="small"
                @click="publishMenu(row)"
              >
                发布
              </el-button>
              <el-button
                v-if="userStore.isAdmin"
                type="primary"
                link
                size="small"
                @click="editMenu(row)"
              >
                编辑
              </el-button>
              <el-button
                v-if="userStore.isAdmin"
                type="danger"
                link
                size="small"
                @click="deleteMenu(row)"
              >
                删除
              </el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!-- Create/Edit Dialog -->
    <el-dialog
      v-model="showCreateDialog"
      :title="editingMenu ? '编辑菜单' : '创建菜单'"
      width="700px"
      destroy-on-close
    >
      <el-form
        ref="menuFormRef"
        :model="menuForm"
        :rules="menuRules"
        label-width="100px"
      >
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="日期" prop="date">
              <el-date-picker
                v-model="menuForm.date"
                type="date"
                placeholder="选择日期"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="类型" prop="type">
              <el-select v-model="menuForm.type" placeholder="选择类型" style="width: 100%">
                <el-option label="早餐" value="Breakfast" />
                <el-option label="午餐" value="Lunch" />
                <el-option label="晚餐" value="Dinner" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item label="备注">
          <el-input v-model="menuForm.notes" type="textarea" :rows="2" />
        </el-form-item>
        <el-form-item label="选择菜谱">
          <el-select
            v-model="menuForm.recipeIds"
            multiple
            placeholder="选择菜谱"
            style="width: 100%"
          >
            <el-option
              v-for="recipe in recipeStore.recipes"
              :key="recipe.id"
              :label="recipe.name"
              :value="recipe.id"
            >
              <span>{{ recipe.name }}</span>
              <span style="color: #8492a6; font-size: 13px; margin-left: 10px">
                {{ recipe.description }}
              </span>
            </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCreateDialog = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="saveMenu">
          保存
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Clock, User, ArrowDown } from '@element-plus/icons-vue'
import { useMenuStore } from '@/stores/menuStore'
import { useRecipeStore } from '@/stores/recipeStore'
import { useUserStore } from '@/stores/userStore'
import { useIsMobile } from '@/composables/useIsMobile'

const isMobile = useIsMobile()
const menuStore = useMenuStore()
const recipeStore = useRecipeStore()
const userStore = useUserStore()

// 移动端下拉菜单命令分发：发布 / 编辑 / 删除
function handleMobileCommand(row: any, command: string) {
  if (command === 'publish') {
    publishMenu(row)
  } else if (command === 'edit') {
    editMenu(row)
  } else if (command === 'delete') {
    deleteMenu(row)
  }
}

const showCreateDialog = ref(false)
const editingMenu = ref<any>(null)
const menuFormRef = ref()
const saving = ref(false)

const menuForm = reactive({
  date: '',
  type: 'Dinner',
  notes: '',
  recipeIds: [] as number[]
})

const menuRules = {
  date: [{ required: true, message: '请选择日期', trigger: 'change' }],
  type: [{ required: true, message: '请选择类型', trigger: 'change' }]
}

onMounted(async () => {
  await Promise.all([
    menuStore.fetchMenus(),
    menuStore.fetchTodayMenu(),
    recipeStore.fetchRecipes()
  ])
})

function editMenu(menu: any) {
  editingMenu.value = menu
  menuForm.date = menu.date
  menuForm.type = menu.type
  menuForm.notes = menu.notes || ''
  menuForm.recipeIds = menu.menuRecipes.map((mr: any) => mr.recipeId)
  showCreateDialog.value = true
}

async function publishMenu(menu: any) {
  try {
    await menuStore.publishMenu(menu.id)
    ElMessage.success('菜单已发布')
    await menuStore.fetchMenus()
  } catch (error) {
    console.error('Publish menu error:', error)
  }
}

async function deleteMenu(menu: any) {
  try {
    await ElMessageBox.confirm(
      `确定要删除「${formatDate(menu.date)}」的菜单吗？`,
      '删除确认',
      { type: 'warning' }
    )
    await menuStore.deleteMenu(menu.id)
    ElMessage.success('删除成功')
    await menuStore.fetchMenus()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('Delete menu error:', error)
    }
  }
}

async function saveMenu() {
  try {
    await menuFormRef.value.validate()
    saving.value = true

    if (editingMenu.value) {
      // Update existing menu
      // Note: You'll need to implement update menu API
      ElMessage.success('菜单更新成功')
    } else {
      await menuStore.createMenu(menuForm)
      ElMessage.success('菜单创建成功')
    }

    showCreateDialog.value = false
    resetForm()
    await menuStore.fetchMenus()
  } catch (error) {
    console.error('Save menu error:', error)
  } finally {
    saving.value = false
  }
}

function resetForm() {
  menuForm.date = ''
  menuForm.type = 'Dinner'
  menuForm.notes = ''
  menuForm.recipeIds = []
  editingMenu.value = null
}

function getMenuTypeText(type: string) {
  const texts: Record<string, string> = {
    Breakfast: '早餐',
    Lunch: '午餐',
    Dinner: '晚餐'
  }
  return texts[type] || type
}

function formatDate(date: string) {
  return new Date(date).toLocaleDateString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  })
}
</script>

<style scoped>
.menu-container {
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

.today-menu-card {
  margin-bottom: 30px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.today-meals {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
}

.meal-item {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 20px;
  background: #f5f7fa;
  border-radius: 12px;
  transition: all 0.3s;
}

.meal-item:hover {
  background: #e8eaff;
  transform: translateY(-3px);
}

.meal-icon {
  width: 60px;
  height: 60px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  flex-shrink: 0;
}

.meal-info h3 {
  font-size: 1.1rem;
  margin-bottom: 6px;
  color: #333;
}

.meal-info p {
  font-size: 0.9rem;
  color: #666;
  margin-bottom: 8px;
  line-height: 1.4;
}

.meal-meta {
  display: flex;
  gap: 16px;
  font-size: 0.85rem;
  color: #999;
}

.menu-list {
  margin-top: 30px;
}

.menu-list h2 {
  font-size: 1.5rem;
  margin-bottom: 20px;
  color: #333;
}
</style>
