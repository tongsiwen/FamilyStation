import { defineStore } from 'pinia'
import { ref } from 'vue'
import { aiApi } from '@/api/ai'
import type { AiRecommendResponse, AiMenuResponse } from '@/api/ai'

export const useAiStore = defineStore('ai', () => {
  const loading = ref(false)
  const recommendation = ref<AiRecommendResponse | null>(null)
  const weeklyMenu = ref<AiMenuResponse | null>(null)

  async function getRecommendation(
    ingredientIds: number[],
    preferences?: Record<string, any>
  ): Promise<AiRecommendResponse> {
    loading.value = true
    try {
      recommendation.value = await aiApi.recommend({ ingredientIds, preferences })
      return recommendation.value
    } finally {
      loading.value = false
    }
  }

  async function generateWeeklyMenu(
    ingredientIds: number[],
    preferences?: Record<string, any>,
    days: number = 7
  ): Promise<AiMenuResponse> {
    loading.value = true
    try {
      weeklyMenu.value = await aiApi.generateMenu({ ingredientIds, preferences, days })
      return weeklyMenu.value
    } finally {
      loading.value = false
    }
  }

  async function analyzeNutrition(recipeIds: number[]) {
    loading.value = true
    try {
      return await aiApi.analyzeNutrition({ recipeIds })
    } finally {
      loading.value = false
    }
  }

  return {
    loading,
    recommendation,
    weeklyMenu,
    getRecommendation,
    generateWeeklyMenu,
    analyzeNutrition
  }
})
