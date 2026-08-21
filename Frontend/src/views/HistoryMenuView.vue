<template>
  <div class="history-container">
    <div class="container-header">
      <h1>📋 历史菜单</h1>
      <p>查看已批准的点菜记录，按日期和餐型分类</p>
    </div>

    <!-- Filter -->
    <el-card class="filter-card">
      <el-form :inline="true">
        <el-form-item label="日期">
          <el-date-picker
            v-model="filterDate"
            type="date"
            placeholder="选择日期"
            format="YYYY-MM-DD"
            value-format="YYYY-MM-DD"
            @change="fetchHistory"
          />
        </el-form-item>
        <el-form-item label="餐型">
          <el-radio-group v-model="filterMealType" @change="fetchHistory">
            <el-radio-button value="">全部</el-radio-button>
            <el-radio-button value="Breakfast">早餐</el-radio-button>
            <el-radio-button value="Lunch">午餐</el-radio-button>
            <el-radio-button value="Dinner">晚餐</el-radio-button>
          </el-radio-group>
        </el-form-item>
        <el-form-item>
          <el-button @click="filterDate = null; filterMealType = ''">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- Grouped Orders -->
    <div v-loading="loading">
      <div
        v-for="group in groupedOrders"
        :key="group.date"
        class="day-group"
      >
        <div class="day-header">
          <h2>{{ group.dateLabel }}</h2>
          <el-tag type="info">{{ group.mealTypeLabel }} · {{ group.orders.length }} 道菜</el-tag>
        </div>

        <el-card
          v-for="order in group.orders"
          :key="order.id"
          class="order-card"
        >
          <div class="order-card-content">
            <div class="order-dish">
              <span class="dish-name">{{ order.dishName }}</span>
              <el-tag
                v-if="order.mealType"
                :type="getMealTypeType(order.mealType)"
                size="small"
              >
                {{ getMealTypeText(order.mealType) }}
              </el-tag>
            </div>
            <div class="order-meta">
              <span class="order-user">👤 {{ order.user?.displayName || '未知' }}</span>
              <span class="order-request" v-if="order.request">📝 {{ order.request }}</span>
              <span class="order-time">⏰ {{ formatDate(order.targetDate) }}</span>
            </div>
          </div>
        </el-card>
      </div>

      <el-empty
        v-if="!loading && allOrders.length > 0 && groupedOrders.length === 0"
        description="该筛选条件下暂无记录"
      />
      <el-empty
        v-if="!loading && allOrders.length === 0"
        description="暂无历史菜单记录"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useOrderStore } from '@/stores/orderStore'

const orderStore = useOrderStore()
const loading = ref(false)
const allOrders = ref<any[]>([])
const filterDate = ref<string | null>(null)
const filterMealType = ref('')

const groupedOrders = computed(() => {
  let orders = allOrders.value

  if (filterDate.value) {
    orders = orders.filter(o => {
      const d = new Date(o.targetDate).toISOString().slice(0, 10)
      return d === filterDate.value
    })
  }

  if (filterMealType.value) {
    orders = orders.filter(o => o.mealType === filterMealType.value)
  }

  // Group by date then meal type
  const groups: Record<string, any[]> = {}
  for (const order of orders) {
    const date = new Date(order.targetDate).toISOString().slice(0, 10)
    const key = `${date}_${order.mealType}`
    if (!groups[key]) {
      groups[key] = []
    }
    groups[key].push(order)
  }

  return Object.entries(groups)
    .sort(([a], [b]) => a.localeCompare(b))
    .map(([key, orders]) => {
      const [dateStr, mealType] = key.split('_')
      const date = new Date(dateStr)
      return {
        date: dateStr,
        dateLabel: date.toLocaleDateString('zh-CN', {
          year: 'numeric',
          month: 'long',
          day: 'numeric',
          weekday: 'long'
        }),
        mealType,
        mealTypeLabel: getMealTypeText(mealType),
        orders
      }
    })
})

async function fetchHistory() {
  loading.value = true
  try {
    const params: any = {}
    if (filterDate.value) params.date = filterDate.value
    if (filterMealType.value) params.mealType = filterMealType.value
    allOrders.value = await orderStore.fetchApprovedOrders(params)
  } finally {
    loading.value = false
  }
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

function formatDate(date: string) {
  return new Date(date).toLocaleDateString('zh-CN', {
    month: '2-digit',
    day: '2-digit'
  })
}

onMounted(() => {
  fetchHistory()
})
</script>

<style scoped>
.history-container {
  max-width: 1000px;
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

.filter-card {
  margin-bottom: 24px;
}

.day-group {
  margin-bottom: 32px;
}

.day-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
  padding-bottom: 8px;
  border-bottom: 2px solid #667eea;
}

.day-header h2 {
  font-size: 1.3rem;
  color: #333;
  margin: 0;
}

.order-card {
  margin-bottom: 12px;
  border-radius: 8px;
}

.order-card:hover {
  box-shadow: 0 4px 16px rgba(102, 126, 234, 0.15);
}

.order-card-content {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.order-dish {
  display: flex;
  align-items: center;
  gap: 12px;
}

.dish-name {
  font-size: 1.1rem;
  font-weight: 600;
  color: #333;
}

.order-meta {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 4px;
  font-size: 0.85rem;
  color: #666;
}

.order-request {
  color: #999;
}

@media (max-width: 768px) {
  .order-card-content {
    flex-direction: column;
    align-items: flex-start;
    gap: 8px;
  }

  .order-meta {
    align-items: flex-start;
  }
}
</style>
