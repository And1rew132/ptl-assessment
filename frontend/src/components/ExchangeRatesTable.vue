<script setup lang="ts">
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import type { ExchangeRate } from '../utils/api'

defineProps<{
  loading: boolean
  rates: ExchangeRate[]
}>()
</script>

<template>
  <DataTable :value="rates" data-key="currency" :loading="loading" scrollable scroll-height="420px">
    <Column field="currency" header="Currency" />
    <Column field="rateToEuro" header="Rate to EUR">
      <template #body="{ data }">
        {{ data.rateToEuro }}
      </template>
    </Column>
  </DataTable>
</template>
