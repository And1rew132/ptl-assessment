<script setup lang="ts">
import Button from 'primevue/button'

defineProps<{
  syncLoading: boolean
}>()

defineEmits<{
  createWallet: []
  syncRates: []
}>()
</script>

<template>
  <section class="toolbar">
    <div>
      <h1>PTL Wallets</h1>
      <p>Wallet operations and latest ECB exchange rates</p>
    </div>

    <div class="actions">
      <Button icon="pi pi-refresh" label="Sync rates" severity="secondary" :loading="syncLoading" @click="$emit('syncRates')" />
      <Button icon="pi pi-plus" label="Create wallet" @click="$emit('createWallet')" />
    </div>
  </section>
</template>
