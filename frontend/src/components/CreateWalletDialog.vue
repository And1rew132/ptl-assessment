<script setup lang="ts">
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputNumber from 'primevue/inputnumber'
import Select from 'primevue/select'
import { currencyOptions, type Currency } from '../utils/walletOptions'

export interface CreateWalletForm {
  initialBalance: number | null
  currency: Currency
}

defineProps<{
  submitting: boolean
}>()

const visible = defineModel<boolean>('visible', { required: true })
const form = defineModel<CreateWalletForm>('form', { required: true })

defineEmits<{
  submit: []
}>()
</script>

<template>
  <Dialog v-model:visible="visible" modal header="Create wallet" :style="{ width: '28rem' }">
    <form class="dialog-form" @submit.prevent="$emit('submit')">
      <label>
        Currency
        <Select v-model="form.currency" :options="currencyOptions" fluid />
      </label>
      <label>
        Initial balance
        <InputNumber v-model="form.initialBalance" input-id="initialBalance" mode="decimal" :min-fraction-digits="2" fluid />
      </label>
      <Button type="submit" icon="pi pi-check" label="Create" :loading="submitting" />
    </form>
  </Dialog>
</template>
