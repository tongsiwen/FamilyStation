import api from './http'

export interface Recipe {
  id: number
  name: string
  description: string
  instructions: string
  preparationTime: number
  difficulty: string
  servings: number
  category: string
  imageUrl: string | null
  isFavorite: boolean
  createdAt: string
  updatedAt: string | null
  recipeIngredients: RecipeIngredient[]
}

export interface RecipeIngredient {
  ingredientId: number
  quantity: string
  unit: string | null
  ingredient: Ingredient
}

export interface Ingredient {
  id: number
  name: string
  category: string
  description: string | null
  stockQuantity: number
  expiryDate: string | null
  isActive: boolean
}

export interface CreateRecipeDto {
  name: string
  description: string
  instructions: string
  preparationTime: number
  difficulty: string
  servings: number
  category: string
  imageUrl?: string
  ingredients?: RecipeIngredientDto[]
}

export interface UpdateRecipeDto {
  name: string
  description: string
  instructions: string
  preparationTime: number
  difficulty: string
  servings: number
  category: string
  imageUrl?: string
  ingredients?: RecipeIngredientDto[]
}

export interface RecipeIngredientDto {
  ingredientId: number
  quantity: string
  unit?: string
}

export const recipeApi = {
  getAll: async (params?: { category?: string; page?: number; pageSize?: number }) =>
    (await api.get<Recipe[]>('/recipes', { params })).data,

  getById: async (id: number) => (await api.get<Recipe>(`/recipes/${id}`)).data,

  getByIngredients: async (ingredientIds: number[]) =>
    (await api.get<Recipe[]>('/recipes/by-ingredients', { params: { ingredientIds } })).data,

  create: async (data: CreateRecipeDto) => (await api.post<Recipe>('/recipes', data)).data,

  uploadImage: async (file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    // 必须显式指定 multipart/form-data，否则会被 http.ts 默认的 application/json 覆盖导致 415
    return (
      await api.post<{ url: string }>('/recipes/upload-image', formData, {
        headers: { 'Content-Type': 'multipart/form-data' }
      })
    ).data
  },

  update: async (id: number, data: UpdateRecipeDto) =>
    (await api.put<Recipe>(`/recipes/${id}`, data)).data,

  delete: async (id: number) => (await api.delete(`/recipes/${id}`)).data,

  toggleFavorite: async (id: number) => (await api.post<Recipe>(`/recipes/${id}/favorite`)).data
}
