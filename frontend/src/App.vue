<script setup lang="ts">
import { onMounted } from 'vue'
import Message from 'primevue/message'
import AppPanel from './components/AppPanel.vue'
import AppToolbar from './components/AppToolbar.vue'
import CreateWalletDialog from './components/CreateWalletDialog.vue'
import ExchangeRatesTable from './components/ExchangeRatesTable.vue'
import ModifyBalanceDialog from './components/ModifyBalanceDialog.vue'
import WalletTable from './components/WalletTable.vue'
import { useWalletDashboard } from './composables/useWalletDashboard'

const {
  wallets,
  rates,
  syncingRates,
  creatingWallet,
  modifyingWallet,
  error,
  createDialogOpen,
  modifyDialogOpen,
  createForm,
  modifyForm,
  latestRateDate,
  tableLoading,
  loadAll,
  openCreateDialog,
  openModifyDialog,
  submitCreateWallet,
  submitModifyWallet,
  syncRates,
} = useWalletDashboard()

onMounted(loadAll)
</script>

<template>
  <main class="app-shell">
    <AppToolbar :sync-loading="syncingRates" @sync-rates="syncRates" @create-wallet="openCreateDialog" />

    <Message v-if="error" severity="error" :closable="false">{{ error }}</Message>

    <section class="content-grid">
      <AppPanel :tag="`${wallets.length} total`" severity="info" title="Wallets">
        <WalletTable :loading="tableLoading" :wallets="wallets" @modify="openModifyDialog" />
      </AppPanel>

      <AppPanel :tag="latestRateDate" severity="secondary" title="Exchange Rates">
        <ExchangeRatesTable :loading="tableLoading" :rates="rates" />
      </AppPanel>
    </section>

    <CreateWalletDialog
      v-model:visible="createDialogOpen"
      v-model:form="createForm"
      :submitting="creatingWallet"
      @submit="submitCreateWallet"
    />
    <ModifyBalanceDialog
      v-model:visible="modifyDialogOpen"
      v-model:form="modifyForm"
      :submitting="modifyingWallet"
      @submit="submitModifyWallet"
    />
  </main>
</template>
