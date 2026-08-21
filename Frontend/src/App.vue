<template>
  <el-container class="app-container">
    <el-header class="app-header">
      <div class="header-content">
        <router-link to="/" class="logo">
          <el-icon size="28"><Food /></el-icon>
          <span class="logo-text">家庭智慧餐厅</span>
        </router-link>
        <el-menu
          mode="horizontal"
          :router="true"
          :default-active="activeMenu"
          class="main-menu desktop-menu"
        >
          <el-menu-item v-for="item in menuItems" :key="item.index" :index="item.index">
            <el-icon><component :is="item.icon" /></el-icon>
            <el-badge
              v-if="item.badge"
              :value="item.badge"
            />
            <span>{{ item.title }}</span>
          </el-menu-item>
        </el-menu>
        <div class="user-actions">
          <el-button class="menu-toggle" text @click="mobileMenuOpen = true">
            <el-icon :size="26" color="#fff"><Operation /></el-icon>
          </el-button>
          <template v-if="userStore.isLoggedIn">
            <el-dropdown>
              <span class="user-info">
                <el-avatar :size="32">
                  {{ userStore.currentUser?.displayName?.charAt(0) || 'U' }}
                </el-avatar>
                <span class="username">{{ userStore.currentUser?.displayName }}</span>
              </span>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item @click="router.push('/profile')">
                    <el-icon><User /></el-icon>
                    个人中心
                  </el-dropdown-item>
                  <el-dropdown-item divided @click="handleLogout">
                    <el-icon><SwitchButton /></el-icon>
                    退出登录
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </template>
          <template v-else>
            <el-button type="primary" @click="router.push('/login')">登录</el-button>
          </template>
        </div>
      </div>
    </el-header>

    <!-- 移动端抽屉菜单 -->
    <el-drawer
      v-model="mobileMenuOpen"
      direction="ltr"
      size="260px"
      :with-header="false"
      class="mobile-drawer"
    >
      <div class="drawer-header">
        <el-icon size="24" color="#667eea"><Food /></el-icon>
        <span>家庭智慧餐厅</span>
      </div>
      <el-menu
        :key="activeMenu"
        mode="vertical"
        :default-active="activeMenu"
        class="drawer-menu"
        @select="handleMobileSelect"
      >
        <el-menu-item v-for="item in menuItems" :key="item.index" :index="item.index">
          <el-icon><component :is="item.icon" /></el-icon>
          <el-badge v-if="item.badge" :value="item.badge" />
          <span>{{ item.title }}</span>
        </el-menu-item>
      </el-menu>
    </el-drawer>

    <el-main class="app-main">
      <router-view v-slot="{ Component }">
        <transition name="fade" mode="out-in">
          <component :is="Component" />
        </transition>
      </router-view>
    </el-main>

    <el-footer class="app-footer">
      <p>&copy; 2026 家庭智慧餐厅 - Family Kitchen. 让家庭用餐更智能、更温馨。</p>
    </el-footer>
  </el-container>
</template>

<script setup>
import { computed, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '@/stores/userStore'
import { useOrderStore } from '@/stores/orderStore'
import { ElMessage } from 'element-plus'

const router = useRouter()
const userStore = useUserStore()
const orderStore = useOrderStore()

const activeMenu = computed(() => router.currentRoute.value.path)
const isAdmin = computed(() => userStore.isAdmin)
const isChef = computed(() => userStore.isChef)
const mobileMenuOpen = ref(false)

// 导航菜单项（桌面横向菜单与移动端抽屉菜单共用）
const menuItems = computed(() => [
  { index: '/recipes', title: '菜谱', icon: 'Document' },
  { index: '/order', title: '点菜', icon: 'ShoppingCart' },
  { index: '/ingredients', title: '食材', icon: 'Grape' },
  { index: '/menu', title: '菜单管理', icon: 'Calendar', show: isAdmin.value },
  { index: '/users', title: '用户管理', icon: 'User', show: isAdmin.value },
  {
    index: '/chef-orders',
    title: '待办订单',
    icon: 'DocumentChecked',
    show: isChef.value,
    badge: orderStore.pendingOrders?.length || 0
  },
  { index: '/history-menu', title: '历史菜单', icon: 'List' }
].filter(item => item.show !== false))

function handleMobileSelect(index) {
  router.push(index)
  mobileMenuOpen.value = false
}

// Fetch pending orders for chef notification whenever login state changes
// (watch covers both fresh login and page load with restored session)
watch(
  () => userStore.isLoggedIn && userStore.isChef,
  async (isChefLoggedIn) => {
    if (!isChefLoggedIn) return
    try {
      await orderStore.fetchPendingOrders()
      const count = orderStore.pendingOrders.length
      if (count > 0) {
        ElMessage.info({
          message: `🍳 您有 ${count} 条新的点菜待处理，请及时查看！`,
          duration: 5000,
          showClose: true
        })
      }
    } catch {
      // Silent fail
    }
  },
  { immediate: true }
)

const handleLogout = () => {
  userStore.logout()
  ElMessage.success('已退出登录')
  router.push('/login')
}
</script>

<style scoped>
.app-container {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.app-header {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 0;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
  position: sticky;
  top: 0;
  z-index: 1000;
}

.header-content {
  display: flex;
  align-items: center;
  height: 60px;
  padding: 0 20px;
  gap: 30px;
}

.logo {
  display: flex;
  align-items: center;
  text-decoration: none;
  color: white;
  font-weight: bold;
  font-size: 1.5rem;
  flex-shrink: 0;
}

.logo-text {
  margin-left: 10px;
}

.main-menu {
  flex: 1;
  background: transparent;
  border-bottom: none;
}

.main-menu .el-menu-item {
  color: rgba(255, 255, 255, 0.85);
}

.main-menu .el-menu-item:hover,
.main-menu .el-menu-item.is-active {
  color: white;
  background: rgba(255, 255, 255, 0.15) !important;
}

.user-actions {
  display: flex;
  align-items: center;
  gap: 15px;
  flex-shrink: 0;
  margin-left: auto;
}

.menu-toggle {
  display: none;
  padding: 4px;
}

.drawer-header {
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 1.1rem;
  font-weight: bold;
  color: #333;
  padding: 16px 20px;
  border-bottom: 1px solid #eee;
}

.drawer-menu {
  border-right: none;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 10px;
  cursor: pointer;
  color: white;
  padding: 5px 10px;
  border-radius: 20px;
  transition: background 0.3s;
}

.user-info:hover {
  background: rgba(255, 255, 255, 0.15);
}

.username {
  font-size: 14px;
}

.app-main {
  flex: 1;
  background: #f5f7fa;
  padding: 20px;
}

.app-footer {
  background: #fff;
  text-align: center;
  padding: 20px;
  color: #666;
  border-top: 1px solid #e4e7ed;
}

.fade-enter-active,
.fade-leave-active {
  transition: opacity 0.3s ease;
}

.fade-enter-from,
.fade-leave-to {
  opacity: 0;
}

@media (max-width: 768px) {
  .header-content {
    height: 56px;
    padding: 0 12px;
    gap: 8px;
    flex-wrap: nowrap;
  }

  .desktop-menu {
    display: none;
  }

  .menu-toggle {
    display: inline-flex;
  }

  .logo {
    font-size: 1.1rem;
  }

  .logo-text {
    display: none;
  }

  .username {
    display: none;
  }

  .user-actions {
    gap: 8px;
  }

  .app-main {
    padding: 12px;
  }

  .app-footer {
    padding: 12px;
    font-size: 0.8rem;
  }
}
</style>
