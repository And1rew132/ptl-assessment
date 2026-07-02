<script setup lang="ts">
import { onBeforeUnmount, onMounted } from 'vue'
import Message from 'primevue/message'
import AppPanel from './components/AppPanel.vue'
import AppToolbar from './components/AppToolbar.vue'
import CreateWalletDialog from './components/CreateWalletDialog.vue'
import ExchangeRatesTable from './components/ExchangeRatesTable.vue'
import ModifyBalanceDialog from './components/ModifyBalanceDialog.vue'
import WalletDetailPage from './components/WalletDetailPage.vue'
import WalletTable from './components/WalletTable.vue'
import { useWalletDashboard } from './composables/useWalletDashboard'

const {
  wallets,
  rates,
  transactions,
  syncingRates,
  creatingWallet,
  modifyingWallet,
  loadingTransactions,
  error,
  createDialogOpen,
  modifyDialogOpen,
  createForm,
  modifyForm,
  latestRateDate,
  tableLoading,
  selectedWalletDetails,
  showingWalletDetails,
  loadAll,
  closeWalletDetails,
  openCreateDialog,
  openWalletDetails,
  openModifyDialog,
  syncRouteFromLocation,
  submitCreateWallet,
  submitModifyWallet,
  syncRates,
} = useWalletDashboard()

onMounted(() => {
  window.addEventListener('popstate', syncRouteFromLocation)
  void loadAll()
})

onBeforeUnmount(() => {
  window.removeEventListener('popstate', syncRouteFromLocation)
})
</script>

<template>
  <main class="app-shell">
    <AppToolbar :sync-loading="syncingRates" @sync-rates="syncRates" @create-wallet="openCreateDialog" />

    <Message v-if="error" severity="error" :closable="false">{{ error }}</Message>

    <WalletDetailPage
      v-if="showingWalletDetails"
      :wallet="selectedWalletDetails"
      :loading="loadingTransactions || tableLoading"
      :transactions="transactions"
      @back="closeWalletDetails"
    />

    <section v-else class="content-grid">
      <AppPanel :tag="`${wallets.length} total`" severity="info" title="Wallets">
        <WalletTable :loading="tableLoading" :wallets="wallets" @view="openWalletDetails" @modify="openModifyDialog" />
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
