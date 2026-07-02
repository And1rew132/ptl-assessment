<script setup lang="ts">
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputNumber from 'primevue/inputnumber'
import Select from 'primevue/select'
import type { BalanceOperation } from '../utils/api'
import { currencyOptions, operationOptions, type Currency } from '../utils/walletOptions'

export interface ModifyBalanceForm {
  amount: number | null
  currency: Currency
  operation: BalanceOperation
}

defineProps<{
  submitting: boolean
}>()

const visible = defineModel<boolean>('visible', { required: true })
const form = defineModel<ModifyBalanceForm>('form', { required: true })

defineEmits<{
  submit: []
}>()
</script>

<template>
  <Dialog v-model:visible="visible" modal header="Modify balance" :style="{ width: '28rem' }">
    <form class="dialog-form" @submit.prevent="$emit('submit')">
      <label>
        Operation
        <Select v-model="form.operation" :options="operationOptions" option-label="label" option-value="value" fluid />
      </label>
      <label>
        Currency
        <Select v-model="form.currency" :options="currencyOptions" fluid />
      </label>
      <label>
        Amount
        <InputNumber v-model="form.amount" input-id="amount" mode="decimal" :min="0" :min-fraction-digits="2" fluid />
      </label>
      <Button type="submit" icon="pi pi-check" label="Apply" :loading="submitting" />
    </form>
  </Dialog>
</template>
