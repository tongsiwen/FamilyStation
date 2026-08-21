<template>
  <el-dialog
    :model-value="modelValue"
    title="🧠 AI 食材分析"
    width="560px"
    @update:model-value="$emit('update:modelValue', $event)"
  >
    <div v-loading="loading" class="analysis-body">
      <template v-if="!loading && analysis">
        <el-alert
          :type="analysis.missingIngredients.length > 0 ? 'warning' : 'success'"
          :title="analysis.summary"
          show-icon
          :closable="false"
          style="margin-bottom: 16px;"
        />
        <el-table :data="analysis.requiredIngredients" size="small" stripe>
          <el-table-column prop="name" label="所需食材" min-width="100">
            <template #default="{ row }">
              <span>{{ row.name }}</span>
              <span v-if="row.aliases && row.aliases.length" class="aliases">
                （{{ row.aliases.join('/') }}）
              </span>
            </template>
          </el-table-column>
          <el-table-column label="库存比对" min-width="180">
            <template #default="{ row }">
              <template v-if="row.matched">
                <el-tag type="success" size="small">
                  库存有：{{ row.ingredientName }}（余 {{ row.stockQuantity }}）
                </el-tag>
              </template>
              <template v-else>
                <el-tag type="danger" size="small">可能缺少</el-tag>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="相似度" width="80" align="center">
            <template #default="{ row }">
              <span class="similarity">{{ Math.round(row.similarity * 100) }}%</span>
            </template>
          </el-table-column>
        </el-table>
        <p class="analysis-tip">
          分析由 AI 根据菜名与特殊要求生成，并通过向量相似度与当前库存比对，仅供参考。
        </p>
      </template>
      <el-empty v-if="!loading && !analysis" description="暂无分析结果" />
    </div>
    <template #footer>
      <el-button type="primary" @click="$emit('update:modelValue', false)">知道了</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import type { DishIngredientAnalysis } from '@/api/ai'

defineProps<{
  modelValue: boolean
  loading: boolean
  analysis: DishIngredientAnalysis | null
}>()

defineEmits<{
  (e: 'update:modelValue', value: boolean): void
}>()
</script>

<style scoped>
.analysis-body {
  min-height: 120px;
}

.aliases {
  color: #999;
  font-size: 12px;
}

.similarity {
  color: #909399;
  font-size: 12px;
}

.analysis-tip {
  margin-top: 12px;
  color: #aaa;
  font-size: 12px;
  line-height: 1.5;
}
</style>
