import { defineStore } from 'pinia'
import { ref } from 'vue'
import { orderApi } from '@/api/order'
import type { Order } from '@/api/order'

export const useOrderStore = defineStore('order', () => {
  const orders = ref<Order[]>([])
  const pendingOrders = ref<Order[]>([])
  const loading = ref(false)
  const currentOrder = ref<Order | null>(null)

  async function fetchOrders(params?: { page?: number; pageSize?: number }) {
    loading.value = true
    try {
      orders.value = await orderApi.getAll(params)
    } finally {
      loading.value = false
    }
  }

  async function fetchOrderById(id: number) {
    loading.value = true
    try {
      currentOrder.value = await orderApi.getById(id)
      return currentOrder.value
    } finally {
      loading.value = false
    }
  }

  async function fetchPendingOrders() {
    loading.value = true
    try {
      pendingOrders.value = await orderApi.getPending()
      return pendingOrders.value
    } finally {
      loading.value = false
    }
  }

  async function fetchOrdersByUser() {
    loading.value = true
    try {
      orders.value = await orderApi.getByUser()
    } finally {
      loading.value = false
    }
  }

  // Refresh pending count (called after order operations)
  async function fetchApprovedOrders(params?: { date?: string; mealType?: string }) {
    return orderApi.getApproved(params)
  }

  async function refreshPendingCount() {
    pendingOrders.value = await orderApi.getPending()
  }

  async function createOrder(data: Parameters<typeof orderApi.create>[0]) {
    return await orderApi.create(data)
  }

  async function updateOrderStatus(
    id: number,
    data: Parameters<typeof orderApi.updateStatus>[1]
  ) {
    return await orderApi.updateStatus(id, data)
  }

  return {
    orders,
    pendingOrders,
    loading,
    currentOrder,
    fetchOrders,
    fetchOrderById,
    fetchPendingOrders,
    fetchOrdersByUser,
    fetchApprovedOrders,
    refreshPendingCount,
    createOrder,
    updateOrderStatus
  }
})
