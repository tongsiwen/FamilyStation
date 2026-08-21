<template>
  <div class="users-container">
    <div class="container-header">
      <h1>👥 用户管理</h1>
      <p>管理员可以查看和管理所有用户账户</p>
    </div>

    <el-card class="users-card">
      <template #header>
        <div class="card-header">
          <span>用户列表</span>
          <el-tag type="info">{{ users.length }} 个用户</el-tag>
        </div>
      </template>

      <el-table :data="users" stripe v-loading="loading" :key="isMobile ? 'mobile' : 'desktop'">
        <el-table-column v-if="!isMobile" prop="id" label="ID" width="80" />
        <el-table-column prop="displayName" label="显示名称" :width="isMobile ? 100 : 150" />
        <el-table-column v-if="!isMobile" prop="username" label="用户名" width="150" />
        <el-table-column v-if="!isMobile" prop="email" label="邮箱" min-width="200" />
        <el-table-column prop="role" label="角色" :width="isMobile ? 80 : 120">
          <template #default="{ row }">
            <el-tag
              :type="getRoleTagType(row.role)"
              size="small"
            >
              {{ getRoleDisplay(row.role) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="isActive" label="状态" :width="isMobile ? 70 : 100">
          <template #default="{ row }">
            <el-tag :type="row.isActive ? 'success' : 'danger'" size="small">
              {{ row.isActive ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="!isMobile" prop="createdAt" label="创建时间" width="180">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        <el-table-column label="操作" :width="isMobile ? 80 : 250" fixed="right">
          <template #default="{ row }">
            <!-- 移动端：所有操作收纳进一个下拉菜单 -->
            <el-dropdown v-if="isMobile" @command="(command: string) => handleMobileCommand(row, command)">
              <el-button size="small" type="primary">
                操作<el-icon class="el-icon--right"><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item command="role-Admin">设为管理员</el-dropdown-item>
                  <el-dropdown-item command="role-Chef">设为厨师</el-dropdown-item>
                  <el-dropdown-item command="role-Member">设为家庭成员</el-dropdown-item>
                  <el-dropdown-item divided :command="'toggle'">
                    {{ row.isActive ? '禁用用户' : '启用用户' }}
                  </el-dropdown-item>
                  <el-dropdown-item command="delete">删除用户</el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>

            <!-- 桌面端：保持原有按钮布局 -->
            <template v-else>
              <el-dropdown @command="(command: string) => handleRoleChange(row, command)">
              <el-button size="small" type="primary">
                分配角色<el-icon class="el-icon--right"><ArrowDown /></el-icon>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item command="Admin">
                    <el-tag type="danger" size="small">管理员</el-tag>
                  </el-dropdown-item>
                  <el-dropdown-item command="Chef">
                    <el-tag type="warning" size="small">厨师</el-tag>
                  </el-dropdown-item>
                  <el-dropdown-item command="Member">
                    <el-tag type="success" size="small">家庭成员</el-tag>
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>

            <el-button
              size="small"
              :type="row.isActive ? 'warning' : 'success'"
              @click="handleToggleActive(row)"
              style="margin-left: 8px;"
            >
              {{ row.isActive ? '禁用' : '启用' }}
            </el-button>

              <el-button
                size="small"
                type="danger"
                @click="handleDelete(row)"
                style="margin-left: 8px;"
              >
                删除
              </el-button>
            </template>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- Role Change Dialog -->
    <el-dialog v-model="roleDialogVisible" title="分配角色" width="400px">
      <el-form label-width="80px">
        <el-form-item label="用户">
          <el-input :value="selectedUser?.displayName" disabled />
        </el-form-item>
        <el-form-item label="当前角色">
          <el-tag :type="getRoleTagType(selectedUser?.role)">
            {{ getRoleDisplay(selectedUser?.role) }}
          </el-tag>
        </el-form-item>
        <el-form-item label="新角色">
          <el-radio-group v-model="newRole">
            <el-radio value="Admin">
              <el-tag type="danger" size="small">管理员</el-tag>
            </el-radio>
            <el-radio value="Chef">
              <el-tag type="warning" size="small">厨师</el-tag>
            </el-radio>
            <el-radio value="Member">
              <el-tag type="success" size="small">家庭成员</el-tag>
            </el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="roleDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmRoleChange" :loading="updatingRole">
          确认
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import { useUserStore } from '@/stores/userStore'
import type { User } from '@/api/auth'
import { useIsMobile } from '@/composables/useIsMobile'

const isMobile = useIsMobile()
const userStore = useUserStore()
const users = ref<User[]>([])
const loading = ref(false)
const roleDialogVisible = ref(false)
const selectedUser = ref<User | null>(null)
const newRole = ref('')
const updatingRole = ref(false)

const roleDisplay: Record<string, string> = {
  Admin: '管理员',
  Chef: '厨师',
  Member: '家庭成员'
}

const roleTagType: Record<string, 'danger' | 'warning' | 'success'> = {
  Admin: 'danger',
  Chef: 'warning',
  Member: 'success'
}

function getRoleDisplay(role: string | undefined) {
  return roleDisplay[role || 'Member'] || '家庭成员'
}

function getRoleTagType(role: string | undefined) {
  return roleTagType[role || 'Member'] || 'info'
}

function formatDate(date: string) {
  return new Date(date).toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

async function fetchUsers() {
  loading.value = true
  try {
    users.value = await userStore.getUsers()
  } catch (error) {
    console.error('Failed to fetch users:', error)
    ElMessage.error('获取用户列表失败')
  } finally {
    loading.value = false
  }
}

function handleRoleChange(user: User, role: string) {
  selectedUser.value = user
  newRole.value = role
  roleDialogVisible.value = true
}

// 移动端下拉菜单命令分发：角色分配 / 启禁用 / 删除
function handleMobileCommand(user: User, command: string) {
  if (command.startsWith('role-')) {
    handleRoleChange(user, command.slice(5))
  } else if (command === 'toggle') {
    handleToggleActive(user)
  } else if (command === 'delete') {
    handleDelete(user)
  }
}

async function confirmRoleChange() {
  if (!selectedUser.value) return

  updatingRole.value = true
  try {
    await userStore.updateUserRole(selectedUser.value.id, newRole.value)
    ElMessage.success('角色更新成功')
    roleDialogVisible.value = false
    await fetchUsers()
  } catch (error) {
    console.error('Failed to update role:', error)
    ElMessage.error('角色更新失败')
  } finally {
    updatingRole.value = false
  }
}

async function handleToggleActive(user: User) {
  try {
    await userStore.toggleUserActive(user.id)
    ElMessage.success(user.isActive ? '已禁用用户' : '已启用用户')
    await fetchUsers()
  } catch (error) {
    console.error('Failed to toggle user:', error)
    ElMessage.error('操作失败')
  }
}

async function handleDelete(user: User) {
  try {
    await ElMessageBox.confirm(
      `确定要删除用户 "${user.displayName}" 吗？此操作不可恢复。`,
      '删除用户',
      {
        confirmButtonText: '确定删除',
        cancelButtonText: '取消',
        type: 'warning',
        confirmButtonClass: 'el-button--danger'
      }
    )

    await userStore.deleteUser(user.id)
    ElMessage.success('用户已删除')
    await fetchUsers()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('Failed to delete user:', error)
      ElMessage.error('删除用户失败')
    }
  }
}

onMounted(() => {
  fetchUsers()
})
</script>

<style scoped>
.users-container {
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

.users-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
</style>
