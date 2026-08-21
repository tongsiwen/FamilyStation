import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { authApi } from '@/api/auth'
import type { User, AuthResponse } from '@/api/auth'

export const useUserStore = defineStore('user', () => {
  const token = ref<string | null>(localStorage.getItem('token'))
  const currentUser = ref<User | null>(null)

  const isLoggedIn = computed(() => !!token.value)
  const isAdmin = computed(() => currentUser.value?.role === 'Admin')
  const isChef = computed(() => currentUser.value?.role === 'Chef')
  const isMember = computed(() => currentUser.value?.role === 'Member')

  // Role display mapping
  const roleDisplay = computed(() => {
    const roles: Record<string, string> = {
      Admin: '管理员',
      Chef: '厨师',
      Member: '家庭成员'
    }
    return roles[currentUser.value?.role || 'Member'] || '家庭成员'
  })

  // Role tag type mapping
  const roleTagType = computed(() => {
    const types: Record<string, 'danger' | 'warning' | 'success'> = {
      Admin: 'danger',
      Chef: 'warning',
      Member: 'success'
    }
    return types[currentUser.value?.role || 'Member'] || 'success'
  })

  // Initialize from localStorage
  const storedUser = localStorage.getItem('user')
  if (storedUser) {
    currentUser.value = JSON.parse(storedUser)
  }

  async function login(username: string, password: string): Promise<AuthResponse> {
    const data = await authApi.login({ username, password })
    token.value = data.token
    currentUser.value = data.user
    localStorage.setItem('token', data.token)
    localStorage.setItem('user', JSON.stringify(data.user))
    return data
  }

  async function register(
    username: string,
    email: string,
    password: string,
    displayName?: string
  ): Promise<AuthResponse> {
    const data = await authApi.register({ username, email, password, displayName })
    token.value = data.token
    currentUser.value = data.user
    localStorage.setItem('token', data.token)
    localStorage.setItem('user', JSON.stringify(data.user))
    return data
  }

  function logout() {
    token.value = null
    currentUser.value = null
    localStorage.removeItem('token')
    localStorage.removeItem('user')
  }

  function getUserById(id: number): Promise<User> {
    return authApi.getUsers().then(users => users.find(u => u.id === id) as User)
  }

  function getUsers(): Promise<User[]> {
    return authApi.getUsers()
  }

  function updateUserRole(id: number, role: string): Promise<User> {
    return authApi.updateUserRole(id, { role })
  }

  async function deleteUser(id: number): Promise<void> {
    await authApi.deleteUser(id)
  }

  function toggleUserActive(id: number): Promise<User> {
    return authApi.toggleUserActive(id)
  }

  return {
    token,
    currentUser,
    isLoggedIn,
    isAdmin,
    isChef,
    isMember,
    roleDisplay,
    roleTagType,
    login,
    register,
    logout,
    updateUserRole,
    deleteUser,
    toggleUserActive,
    getUserById,
    getUsers
  }
})
