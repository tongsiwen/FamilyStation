import { defineStore } from 'pinia'
import { ref } from 'vue'
import { recipeApi } from '@/api/recipe'
import type { Recipe } from '@/api/recipe'

export const useRecipeStore = defineStore('recipe', () => {
  const recipes = ref<Recipe[]>([])
  const loading = ref(false)
  const currentRecipe = ref<Recipe | null>(null)

  async function fetchRecipes(params?: {
    category?: string
    page?: number
    pageSize?: number
  }) {
    loading.value = true
    try {
      recipes.value = await recipeApi.getAll(params)
    } finally {
      loading.value = false
    }
  }

  async function fetchRecipeById(id: number) {
    loading.value = true
    try {
      currentRecipe.value = await recipeApi.getById(id)
      return currentRecipe.value
    } finally {
      loading.value = false
    }
  }

  async function fetchRecipesByIngredients(ingredientIds: number[]) {
    loading.value = true
    try {
      return await recipeApi.getByIngredients(ingredientIds)
    } finally {
      loading.value = false
    }
  }

  async function createRecipe(data: Parameters<typeof recipeApi.create>[0]) {
    return await recipeApi.create(data)
  }

  async function updateRecipe(
    id: number,
    data: Parameters<typeof recipeApi.update>[1]
  ) {
    return await recipeApi.update(id, data)
  }

  async function deleteRecipe(id: number) {
    return await recipeApi.delete(id)
  }

  async function toggleFavorite(id: number) {
    return await recipeApi.toggleFavorite(id)
  }

  return {
    recipes,
    loading,
    currentRecipe,
    fetchRecipes,
    fetchRecipeById,
    fetchRecipesByIngredients,
    createRecipe,
    updateRecipe,
    deleteRecipe,
    toggleFavorite
  }
})
