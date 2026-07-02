<script setup lang="ts">
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import type { WalletTransaction } from '../utils/api'
import { formatMoney } from '../utils/format'
import { formatTransactionDate, getTransactionLabel, getTransactionSignedAmount } from '../utils/transactions'

defineProps<{
  loading: boolean
  transactions: WalletTransaction[]
}>()
</script>

<template>
  <DataTable :value="transactions" data-key="id" :loading="loading" responsive-layout="scroll">
    <Column field="createdAtUtc" header="Date">
      <template #body="{ data }">
        {{ formatTransactionDate(data.createdAtUtc) }}
      </template>
    </Column>
    <Column field="type" header="Type">
      <template #body="{ data }">
        {{ getTransactionLabel(data.type) }}
      </template>
    </Column>
    <Column field="amount" header="Entered Amount">
      <template #body="{ data }">
        {{ formatMoney(data.amount) }} {{ data.currency }}
      </template>
    </Column>
    <Column field="walletAmount" header="Wallet Amount">
      <template #body="{ data }">
        {{ formatMoney(getTransactionSignedAmount(data)) }} {{ data.walletCurrency }}
      </template>
    </Column>
    <Column field="balanceAfter" header="Balance After">
      <template #body="{ data }">
        {{ formatMoney(data.balanceAfter) }} {{ data.walletCurrency }}
      </template>
    </Column>
  </DataTable>
</template>
