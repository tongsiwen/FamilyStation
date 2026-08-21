import api from './http'

export interface User {
  id: number
  username: string
  email: string
  displayName: string
  role: string
  createdAt: string
  isActive: boolean
}

export interface LoginRequest {
  username: string
  password: string
}

export interface RegisterRequest {
  username: string
  email: string
  password: string
  displayName?: string
}

export interface AuthResponse {
  user: User
  token: string
  expiresAt: string
}

export interface UpdateRoleRequest {
  role: string
}

export const authApi = {
  login: async (data: LoginRequest) => (await api.post<AuthResponse>('/auth/login', data)).data,
  register: async (data: RegisterRequest) => (await api.post<AuthResponse>('/auth/register', data)).data,
  getUsers: async () => (await api.get<User[]>('/auth/users')).data,
  updateUserRole: async (id: number, data: UpdateRoleRequest) => (await api.put<User>(`/auth/users/${id}/role`, data)).data,
  deleteUser: async (id: number) => api.delete(`/auth/users/${id}`),
  toggleUserActive: async (id: number) => (await api.put<User>(`/auth/users/${id}/toggle-active`, {})).data
}
