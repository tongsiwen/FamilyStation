import api from './http'

export interface AiRecommendResponse {
  recipes: Recipe[]
  suggestion: string
}

export interface AiMenuResponse {
  days: AiDayMenu[]
}

export interface AiDayMenu {
  day: number
  date: string
  meals: AiMeal[]
}

export interface AiMeal {
  type: string
  recipes: Recipe[]
}

export interface Recipe {
  id: number
  name: string
  description: string
  preparationTime: number
  difficulty: string
  servings: number
}

export interface AiRecommendRequest {
  ingredientIds: number[]
  preferences?: Record<string, any>
}

export interface RequiredIngredientMatch {
  name: string
  aliases: string[]
  matched: boolean
  similarity: number
  ingredientId: number | null
  ingredientName: string | null
  stockQuantity: number | null
}

export interface DishIngredientAnalysis {
  dishName: string
  requiredIngredients: RequiredIngredientMatch[]
  missingIngredients: string[]
  summary: string
}

export const aiApi = {
  recommend: async (data: AiRecommendRequest) =>
    (await api.post<AiRecommendResponse>('/ai/recommend', data)).data,

  generateMenu: async (data: {
    ingredientIds: number[]
    preferences?: Record<string, any>
    days?: number
  }) => (await api.post<AiMenuResponse>('/ai/menu', data)).data,

  analyzeNutrition: async (data: { recipeIds: number[] }) =>
    (await api.post('/ai/nutrition', data)).data,

  // 根据菜名与特殊要求分析所需食材，并与库存做向量比对
  // AI 推理耗时波动较大（实测 2s~10s+），单独放宽超时到 90s
  analyzeDishIngredients: async (data: { dishName: string; request?: string }) =>
    (await api.post<DishIngredientAnalysis>('/ai/analyze-dish', data, { timeout: 90000 })).data
}
