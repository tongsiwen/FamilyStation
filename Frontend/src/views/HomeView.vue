<template>
  <div class="home-container">
    <!-- Hero Section -->
    <section class="hero">
      <div class="hero-content">
        <h1>🍳 家庭智慧餐厅</h1>
        <p class="hero-subtitle">让每一餐都充满家的味道</p>
        <p class="hero-desc">智能点菜 · AI 菜谱推荐 · 食材管理</p>
        <div class="hero-actions">
          <el-button type="primary" size="large" @click="router.push('/order')" class="btn-primary">
            <el-icon><ShoppingCart /></el-icon>
            立即点菜
          </el-button>
          <el-button size="large" @click="router.push('/recipes')" class="btn-secondary">
            <el-icon><Document /></el-icon>
            浏览菜谱
          </el-button>
        </div>
      </div>
      <div class="hero-image">
        <el-icon class="hero-icon" :size="200"><Food /></el-icon>
      </div>
    </section>

    <!-- Feature Cards -->
    <section class="features">
      <h2 class="section-title">核心功能</h2>
      <div class="feature-grid">
        <div class="feature-card" @click="router.push('/recipes')">
          <div class="feature-icon gradient-primary">
            <el-icon :size="40"><Document /></el-icon>
          </div>
          <h3>菜谱管理</h3>
          <p>收藏和分享家庭菜谱，记录每一道家的味道</p>
        </div>

        <div class="feature-card" @click="router.push('/order')">
          <div class="feature-icon gradient-success">
            <el-icon :size="40"><ShoppingCart /></el-icon>
          </div>
          <h3>智能点菜</h3>
          <p>一键提交点菜需求，让家人知道你想吃什么</p>
        </div>

        <div class="feature-card" @click="router.push('/ingredients')">
          <div class="feature-icon gradient-warning">
            <el-icon :size="40"><Grape /></el-icon>
          </div>
          <h3>食材管理</h3>
          <p>管理家中食材库存，及时补充所需食材</p>
        </div>

        <div class="feature-card" @click="router.push('/menu')">
          <div class="feature-icon gradient-info">
            <el-icon :size="40"><Calendar /></el-icon>
          </div>
          <h3>菜单规划</h3>
          <p>AI 智能推荐，根据食材生成健康菜单</p>
        </div>
      </div>
    </section>

    <!-- Today's Menu -->
    <section class="today-menu" v-if="menuStore.todayMenu">
      <div class="section-header">
        <h2>📅 今日菜单</h2>
        <el-button type="primary" link @click="router.push('/menu')">查看全部</el-button>
      </div>
      <div class="menu-cards">
        <div
          v-for="menuRecipe in menuStore.todayMenu.menuRecipes"
          :key="menuRecipe.recipeId"
          class="menu-card"
          @click="router.push(`/recipes/${menuRecipe.recipe.id}`)"
        >
          <div class="menu-card-image">
            <el-icon :size="60"><Document /></el-icon>
          </div>
          <div class="menu-card-info">
            <h4>{{ menuRecipe.recipe.name }}</h4>
            <p>{{ menuRecipe.recipe.description }}</p>
            <div class="menu-card-meta">
              <span><el-icon><Clock /></el-icon> {{ menuRecipe.recipe.preparationTime }} 分钟</span>
              <span><el-icon><User /></el-icon> {{ menuRecipe.recipe.servings }} 人份</span>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Low Stock Warning -->
    <section class="low-stock-warning" v-if="ingredientStore.lowStockIngredients.length > 0">
      <el-alert
        type="warning"
        :title="`⚠️ 食材库存不足：${ingredientStore.lowStockIngredients.length} 种`"
        :description="ingredientStore.lowStockIngredients.map(i => i.name).join('、') + ' 需要补充'"
        show-icon
        closable
      />
    </section>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useMenuStore } from '@/stores/menuStore'
import { useIngredientStore } from '@/stores/ingredientStore'

const router = useRouter()
const menuStore = useMenuStore()
const ingredientStore = useIngredientStore()

onMounted(async () => {
  await menuStore.fetchTodayMenu('Dinner')
  await ingredientStore.fetchLowStock()
})
</script>

<style scoped>
.home-container {
  max-width: 1200px;
  margin: 0 auto;
}

/* Hero Section */
.hero {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 60px 40px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 20px;
  margin-bottom: 40px;
  color: white;
}

.hero-content {
  flex: 1;
  max-width: 500px;
}

.hero h1 {
  font-size: 3rem;
  margin-bottom: 16px;
  font-weight: 700;
}

.hero-subtitle {
  font-size: 1.5rem;
  margin-bottom: 12px;
  opacity: 0.9;
}

.hero-desc {
  font-size: 1.1rem;
  margin-bottom: 30px;
  opacity: 0.8;
}

.hero-actions {
  display: flex;
  gap: 16px;
}

.btn-primary {
  background: white !important;
  color: #667eea !important;
  border: none !important;
  font-weight: 600;
}

.btn-primary:hover {
  background: #f8f9fa !important;
}

.btn-secondary {
  background: transparent !important;
  border: 2px solid white !important;
  color: white !important;
}

.btn-secondary:hover {
  background: rgba(255, 255, 255, 0.1) !important;
}

.hero-image {
  flex-shrink: 0;
}

.hero-icon {
  opacity: 0.3;
  animation: float 3s ease-in-out infinite;
}

@keyframes float {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-20px); }
}

/* Features Section */
.features {
  margin-bottom: 40px;
}

.section-title {
  font-size: 2rem;
  text-align: center;
  margin-bottom: 30px;
  color: #333;
}

.feature-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 24px;
}

.feature-card {
  background: white;
  padding: 30px;
  border-radius: 16px;
  text-align: center;
  cursor: pointer;
  transition: all 0.3s ease;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
}

.feature-card:hover {
  transform: translateY(-8px);
  box-shadow: 0 12px 30px rgba(0, 0, 0, 0.15);
}

.feature-icon {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 0 auto 20px;
  color: white;
}

.feature-card h3 {
  font-size: 1.3rem;
  margin-bottom: 12px;
  color: #333;
}

.feature-card p {
  color: #666;
  line-height: 1.6;
}

/* Today's Menu */
.today-menu {
  margin-bottom: 40px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.menu-cards {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 20px;
}

.menu-card {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  cursor: pointer;
  transition: all 0.3s ease;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
}

.menu-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
}

.menu-card-image {
  height: 150px;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
}

.menu-card-info {
  padding: 20px;
}

.menu-card-info h4 {
  font-size: 1.2rem;
  margin-bottom: 8px;
  color: #333;
}

.menu-card-info p {
  color: #666;
  font-size: 0.9rem;
  margin-bottom: 12px;
  line-height: 1.5;
}

.menu-card-meta {
  display: flex;
  gap: 16px;
  color: #999;
  font-size: 0.85rem;
}

/* Low Stock Warning */
.low-stock-warning {
  margin-bottom: 40px;
}

/* Responsive */
@media (max-width: 768px) {
  .hero {
    flex-direction: column;
    text-align: center;
    padding: 40px 20px;
  }

  .hero h1 {
    font-size: 2rem;
  }

  .hero-subtitle {
    font-size: 1.2rem;
  }

  .hero-desc {
    font-size: 1rem;
  }

  .section-title {
    font-size: 1.5rem;
  }

  .hero-actions {
    justify-content: center;
    flex-wrap: wrap;
  }

  .hero-icon {
    margin-top: 30px;
  }
}
</style>
