import { ref, onMounted, onUnmounted } from 'vue'

const MOBILE_QUERY = '(max-width: 768px)'

/**
 * 响应式断点检测：屏幕宽度 ≤768px 时返回 true。
 * 用于表格列裁剪、操作列收纳等移动端适配。
 */
export function useIsMobile() {
  const isMobile = ref(window.matchMedia(MOBILE_QUERY).matches)
  let mediaQuery: MediaQueryList | null = null

  const handleChange = (e: MediaQueryListEvent) => {
    isMobile.value = e.matches
  }

  onMounted(() => {
    mediaQuery = window.matchMedia(MOBILE_QUERY)
    isMobile.value = mediaQuery.matches
    mediaQuery.addEventListener('change', handleChange)
  })

  onUnmounted(() => {
    mediaQuery?.removeEventListener('change', handleChange)
  })

  return isMobile
}
