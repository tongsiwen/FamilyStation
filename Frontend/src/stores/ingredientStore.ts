import { defineStore } from 'pinia'
import { ref } from 'vue'
import { ingredientApi } from '@/api/ingredient'
import type { Ingredient } from '@/api/ingredient'

export const useIngredientStore = defineStore('ingredient', () => {
  const ingredients = ref<Ingredient[]>([])
  const loading = ref(false)
  const lowStockIngredients = ref<Ingredient[]>([])

  async function fetchIngredients(params?: { category?: string }) {
    loading.value = true
    try {
      ingredients.value = await ingredientApi.getAll(params)
    } finally {
      loading.value = false
    }
  }

  async function fetchIngredientById(id: number) {
    return await ingredientApi.getById(id)
  }

  async function fetchLowStock() {
    lowStockIngredients.value = await ingredientApi.getLowStock()
  }

  async function createIngredient(data: Parameters<typeof ingredientApi.create>[0]) {
    return await ingredientApi.create(data)
  }

  async function updateIngredient(
    id: number,
    data: Parameters<typeof ingredientApi.update>[1]
  ) {
    return await ingredientApi.update(id, data)
  }

  async function deleteIngredient(id: number) {
    return await ingredientApi.delete(id)
  }

  async function updateStock(id: number, quantity: number) {
    return await ingredientApi.updateStock(id, quantity)
  }

  return {
    ingredients,
    loading,
    lowStockIngredients,
    fetchIngredients,
    fetchIngredientById,
    fetchLowStock,
    createIngredient,
    updateIngredient,
    deleteIngredient,
    updateStock
  }
})
