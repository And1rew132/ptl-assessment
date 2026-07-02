import { computed, ref } from 'vue'
import {
  createWallet,
  getApiErrorMessage,
  getExchangeRates,
  getWallets,
  importExchangeRates,
  modifyWalletBalance,
  type BalanceOperation,
  type ExchangeRate,
  type Wallet,
} from '../utils/api'
import type { CreateWalletForm } from '../components/CreateWalletDialog.vue'
import type { ModifyBalanceForm } from '../components/ModifyBalanceDialog.vue'

export function useWalletDashboard() {
  const wallets = ref<Wallet[]>([])
  const rates = ref<ExchangeRate[]>([])
  const dashboardLoading = ref(false)
  const syncingRates = ref(false)
  const creatingWallet = ref(false)
  const modifyingWallet = ref(false)
  const error = ref('')
  const createDialogOpen = ref(false)
  const modifyDialogOpen = ref(false)
  const selectedWallet = ref<Wallet | null>(null)

  const createForm = ref<CreateWalletForm>({ initialBalance: 0, currency: 'EUR' })
  const modifyForm = ref<ModifyBalanceForm>({
    amount: 0,
    currency: 'EUR',
    operation: 'AddFunds',
  })

  const latestRateDate = computed(() => rates.value[0]?.rateDate ?? 'No rates imported')
  const tableLoading = computed(() => dashboardLoading.value || syncingRates.value)

  async function loadAll(showDashboardLoading = true) {
    error.value = ''

    if (showDashboardLoading) {
      dashboardLoading.value = true
    }

    try {
      const [walletResult, rateResult] = await Promise.all([getWallets(), getExchangeRates()])
      wallets.value = walletResult
      rates.value = rateResult
    } catch (err) {
      error.value = getApiErrorMessage(err, 'Unable to load data.')
    } finally {
      if (showDashboardLoading) {
        dashboardLoading.value = false
      }
    }
  }

  async function submitCreateWallet() {
    error.value = ''

    if (createForm.value.initialBalance === null) {
      error.value = 'Initial balance is required.'
      return
    }

    creatingWallet.value = true

    try {
      await createWallet(createForm.value.initialBalance, createForm.value.currency)
      createDialogOpen.value = false
      createForm.value = { initialBalance: 0, currency: 'EUR' }
      await loadAll()
    } catch (err) {
      error.value = getApiErrorMessage(err, 'Unable to create wallet.')
    } finally {
      creatingWallet.value = false
    }
  }

  function openCreateDialog() {
    createDialogOpen.value = true
  }

  function openModifyDialog(wallet: Wallet, operation: BalanceOperation) {
    selectedWallet.value = wallet
    modifyForm.value = { amount: 0, currency: wallet.currency, operation }
    modifyDialogOpen.value = true
  }

  async function submitModifyWallet() {
    if (!selectedWallet.value) {
      return
    }

    error.value = ''

    if (modifyForm.value.amount === null) {
      error.value = 'Amount is required.'
      return
    }

    modifyingWallet.value = true

    try {
      await modifyWalletBalance(
        selectedWallet.value.id,
        modifyForm.value.amount,
        modifyForm.value.currency,
        modifyForm.value.operation,
      )
      modifyDialogOpen.value = false
      await loadAll()
    } catch (err) {
      error.value = getApiErrorMessage(err, 'Unable to modify wallet.')
    } finally {
      modifyingWallet.value = false
    }
  }

  async function syncRates() {
    error.value = ''
    syncingRates.value = true

    try {
      await importExchangeRates()
      await loadAll(false)
    } catch (err) {
      error.value = getApiErrorMessage(err, 'Unable to import exchange rates.')
    } finally {
      syncingRates.value = false
    }
  }

  return {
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
  }
}
