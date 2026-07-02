<script setup lang="ts">
import Button from 'primevue/button'
import AppPanel from './AppPanel.vue'
import WalletTransactionsTable from './WalletTransactionsTable.vue'
import type { Wallet, WalletTransaction } from '../utils/api'
import { formatMoney } from '../utils/format'

defineProps<{
  wallet?: Wallet
  loading: boolean
  transactions: WalletTransaction[]
}>()

defineEmits<{
  back: []
}>()
</script>

<template>
  <section class="detail-layout">
    <div class="detail-heading">
      <Button icon="pi pi-arrow-left" text rounded aria-label="Back to wallets" @click="$emit('back')" />
      <div>
        <h1>Wallet</h1>
        <p v-if="wallet" class="mono">{{ wallet.id }}</p>
      </div>
    </div>

    <div v-if="wallet" class="wallet-summary">
      <div>
        <span>Currency</span>
        <strong>{{ wallet.currency }}</strong>
      </div>
      <div>
        <span>Balance</span>
        <strong>{{ formatMoney(wallet.balance) }}</strong>
      </div>
    </div>

    <AppPanel title="Transactions" :tag="`${transactions.length} total`" severity="info">
      <WalletTransactionsTable :loading="loading" :transactions="transactions" />
    </AppPanel>
  </section>
</template>
