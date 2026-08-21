import api from './http'

export interface Menu {
  id: number
  date: string
  type: string
  notes: string | null
  isPublished: boolean
  createdAt: string
  menuRecipes: MenuRecipe[]
}

export interface MenuRecipe {
  recipeId: number
  position: number
  recipe: Recipe
}

export interface Recipe {
  id: number
  name: string
  description: string
  preparationTime: number
  difficulty: string
  servings: number
  imageUrl: string | null
}

export interface CreateMenuDto {
  date: string
  type: string
  notes?: string
  recipeIds: number[]
}

export const menuApi = {
  getAll: async (params?: { date?: string; type?: string }) =>
    (await api.get<Menu[]>('/menus', { params })).data,

  getById: async (id: number) => (await api.get<Menu>(`/menus/${id}`)).data,

  getToday: async (type?: string) =>
    (await api.get<Menu>(`/menus/today?type=${type || 'Dinner'}`)).data,

  create: async (data: CreateMenuDto) => (await api.post<Menu>('/menus', data)).data,

  publish: async (id: number) => (await api.put<Menu>(`/menus/${id}/publish`)).data,

  delete: async (id: number) => (await api.delete(`/menus/${id}`)).data
}
