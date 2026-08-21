import { defineStore } from 'pinia'
import { ref } from 'vue'
import { menuApi } from '@/api/menu'
import type { Menu } from '@/api/menu'

export const useMenuStore = defineStore('menu', () => {
  const menus = ref<Menu[]>([])
  const loading = ref(false)
  const todayMenu = ref<Menu | null>(null)

  async function fetchMenus(params?: { date?: string; type?: string }) {
    loading.value = true
    try {
      menus.value = await menuApi.getAll(params)
    } finally {
      loading.value = false
    }
  }

  async function fetchMenuById(id: number) {
    loading.value = true
    try {
      return await menuApi.getById(id)
    } finally {
      loading.value = false
    }
  }

  async function fetchTodayMenu(type?: string) {
    loading.value = true
    try {
      todayMenu.value = await menuApi.getToday(type)
      return todayMenu.value
    } finally {
      loading.value = false
    }
  }

  async function createMenu(data: Parameters<typeof menuApi.create>[0]) {
    return await menuApi.create(data)
  }

  async function publishMenu(id: number) {
    return await menuApi.publish(id)
  }

  async function deleteMenu(id: number) {
    return await menuApi.delete(id)
  }

  return {
    menus,
    loading,
    todayMenu,
    fetchMenus,
    fetchMenuById,
    fetchTodayMenu,
    createMenu,
    publishMenu,
    deleteMenu
  }
})
