import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import ModifyBalanceDialog, { type ModifyBalanceForm } from './ModifyBalanceDialog.vue'

describe('ModifyBalanceDialog', () => {
  it('emits submit with the selected operation state', async () => {
    const form: ModifyBalanceForm = {
      amount: 12,
      currency: 'USD',
      operation: 'ForceSubtractFunds',
    }
    const wrapper = mount(ModifyBalanceDialog, {
      props: {
        form,
        visible: true,
        submitting: false,
      },
      global: {
        stubs: dialogFormStubs(),
      },
    })

    await wrapper.get('form').trigger('submit')

    expect(wrapper.emitted('submit')).toHaveLength(1)
    expect(form.operation).toBe('ForceSubtractFunds')
  })
})

function dialogFormStubs() {
  return {
    Button: {
      props: ['label'],
      template: '<button type="submit">{{ label }}</button>',
    },
    Dialog: {
      template: '<section><slot /></section>',
    },
    InputNumber: {
      template: '<input />',
    },
    Select: {
      inheritAttrs: false,
      props: ['modelValue', 'options', 'optionLabel', 'optionValue', 'fluid'],
      template: '<select />',
    },
  }
}
