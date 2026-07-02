<script setup lang="ts">
import Button from 'primevue/button'
import Column from 'primevue/column'
import DataTable from 'primevue/datatable'
import type { BalanceOperation, Wallet } from '../utils/api'
import { formatMoney } from '../utils/format'

defineProps<{
  loading: boolean
  wallets: Wallet[]
}>()

defineEmits<{
  view: [wallet: Wallet]
  modify: [wallet: Wallet, operation: BalanceOperation]
}>()
</script>

<template>
  <DataTable :value="wallets" data-key="id" :loading="loading" responsive-layout="scroll">
    <Column field="id" header="Wallet ID">
      <template #body="{ data }">
        <span class="mono">{{ data.id }}</span>
      </template>
    </Column>
    <Column field="currency" header="Currency" />
    <Column field="balance" header="Balance">
      <template #body="{ data }">
        {{ formatMoney(data.balance) }}
      </template>
    </Column>
    <Column header="Actions">
      <template #body="{ data }">
        <div class="row-actions">
          <Button icon="pi pi-eye" text rounded aria-label="View wallet" @click="$emit('view', data)" />
          <Button icon="pi pi-plus" text rounded aria-label="Add funds" @click="$emit('modify', data, 'AddFunds')" />
          <Button
            icon="pi pi-minus"
            text
            rounded
            severity="warn"
            aria-label="Deduct funds"
            @click="$emit('modify', data, 'SubtractFunds')"
          />
          <Button
            icon="pi pi-arrow-down"
            text
            rounded
            severity="danger"
            aria-label="Force deduct"
            @click="$emit('modify', data, 'ForceSubtractFunds')"
          />
        </div>
      </template>
    </Column>
  </DataTable>
</template>
