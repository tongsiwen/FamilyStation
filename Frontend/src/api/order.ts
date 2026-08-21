import api from './http'

export interface Order {
  id: number
  userId: number
  dishName: string
  request: string
  mealType: string
  targetDate: string
  status: string
  rejectReason: string | null
  orderedAt: string
  processedAt: string | null
  user: User
}

export interface User {
  id: number
  username: string
  displayName: string
}

export interface CreateOrderDto {
  userId: number
  dishName: string
  request: string
  mealType: string
  targetDate: string
}

export interface UpdateOrderStatusDto {
  status: string
  rejectReason?: string
}

export const orderApi = {
  getAll: async (params?: { page?: number; pageSize?: number }) =>
    (await api.get<Order[]>('/orders', { params })).data,

  getById: async (id: number) => (await api.get<Order>(`/orders/${id}`)).data,

  getPending: async () => (await api.get<Order[]>('/orders/pending')).data,

  getApproved: async (params?: { date?: string; mealType?: string }) =>
    (await api.get<Order[]>('/orders/approved', { params })).data,

  getByUser: async () => (await api.post<Order[]>('/orders/by-user')).data,

  create: async (data: CreateOrderDto) => (await api.post<Order>('/orders', data)).data,

  updateStatus: async (id: number, data: UpdateOrderStatusDto) =>
    (await api.put<Order>(`/orders/${id}/status`, data)).data
}
