<template>
  <div class="profile-container">
    <div class="container-header">
      <h1>👤 个人中心</h1>
    </div>

    <div class="profile-content">
      <!-- Profile Info -->
      <el-card class="profile-card">
        <template #header>
          <span>个人信息</span>
        </template>
        <div class="profile-info">
          <div class="avatar-section">
            <el-avatar :size="100" class="avatar">
              {{ userStore.currentUser?.displayName?.charAt(0) || 'U' }}
            </el-avatar>
            <div class="user-details">
              <h2>{{ userStore.currentUser?.displayName }}</h2>
              <p class="username">@{{ userStore.currentUser?.username }}</p>
              <el-tag :type="userStore.roleTagType">
                {{ userStore.roleDisplay }}
              </el-tag>
            </div>
          </div>
        </div>
      </el-card>

      <!-- User Stats -->
      <el-row :gutter="20">
        <el-col :span="8">
          <el-card class="stat-card">
            <div class="stat-value">{{ orderCount }}</div>
            <div class="stat-label">点菜次数</div>
          </el-card>
        </el-col>
        <el-col :span="8">
          <el-card class="stat-card">
            <div class="stat-value">{{ favoriteCount }}</div>
            <div class="stat-label">收藏菜谱</div>
          </el-card>
        </el-col>
        <el-col :span="8">
          <el-card class="stat-card">
            <div class="stat-value">{{ memberSince }}</div>
            <div class="stat-label">加入时长</div>
          </el-card>
        </el-col>
      </el-row>

      <!-- Order History -->
      <el-card class="history-card">
        <template #header>
          <span>点菜历史</span>
        </template>
        <el-table :data="orderHistory" stripe>
          <el-table-column prop="dishName" label="菜名" />
          <el-table-column prop="request" label="要求" show-overflow-tooltip />
          <el-table-column prop="status" label="状态">
            <template #default="{ row }">
              <el-tag :type="getStatusType(row.status)">
                {{ getStatusText(row.status) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="orderedAt" label="时间">
            <template #default="{ row }">
              {{ formatDate(row.orderedAt) }}
            </template>
          </el-table-column>
        </el-table>
        <el-empty v-if="orderHistory.length === 0" description="暂无点菜记录" />
      </el-card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useUserStore } from '@/stores/userStore'
import { useOrderStore } from '@/stores/orderStore'

const userStore = useUserStore()
const orderStore = useOrderStore()

const orderHistory = ref<any[]>([])

const orderCount = computed(() => orderHistory.value.length)
const favoriteCount = computed(() => 0) // TODO: Implement favorite counting
const memberSince = computed(() => {
  if (!userStore.currentUser) return '0'
  const days = Math.floor((Date.now() - new Date(userStore.currentUser.createdAt).getTime()) / (1000 * 60 * 60 * 24))
  return `${days}天`
})

onMounted(async () => {
  await orderStore.fetchOrdersByUser()
  orderHistory.value = orderStore.orders
})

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
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}
</script>

<style scoped>
.profile-container {
  max-width: 1000px;
  margin: 0 auto;
}

.container-header {
  margin-bottom: 30px;
}

.container-header h1 {
  font-size: 2rem;
  color: #333;
}

.profile-content {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.profile-card {
  margin-bottom: 20px;
}

.avatar-section {
  display: flex;
  align-items: center;
  gap: 30px;
}

.avatar {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  font-size: 2.5rem;
  font-weight: bold;
  color: white;
}

.user-details h2 {
  font-size: 1.8rem;
  margin-bottom: 8px;
  color: #333;
}

.username {
  color: #666;
  margin-bottom: 12px;
  font-size: 1rem;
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

.history-card {
  margin-top: 20px;
}
</style>
