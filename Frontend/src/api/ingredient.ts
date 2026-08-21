import api from './http'

export interface Ingredient {
  id: number
  name: string
  category: string
  description: string | null
  stockQuantity: number
  expiryDate: string | null
  isActive: boolean
  createdAt: string
}

export interface CreateIngredientDto {
  name: string
  category: string
  description?: string
  stockQuantity: number
  expiryDate?: string
}

export interface UpdateIngredientDto {
  name: string
  category: string
  description?: string
  stockQuantity: number
  expiryDate?: string
  isActive: boolean
}

export const ingredientApi = {
  getAll: async (params?: { category?: string }) =>
    (await api.get<Ingredient[]>('/ingredients', { params })).data,

  getById: async (id: number) => (await api.get<Ingredient>(`/ingredients/${id}`)).data,

  getLowStock: async () => (await api.get<Ingredient[]>('/ingredients/low-stock')).data,

  create: async (data: CreateIngredientDto) => (await api.post<Ingredient>('/ingredients', data)).data,

  update: async (id: number, data: UpdateIngredientDto) =>
    (await api.put<Ingredient>(`/ingredients/${id}`, data)).data,

  delete: async (id: number) => (await api.delete(`/ingredients/${id}`)).data,

  updateStock: async (id: number, quantity: number) =>
    (await api.patch(`/ingredients/${id}/stock`, { quantity })).data
}
