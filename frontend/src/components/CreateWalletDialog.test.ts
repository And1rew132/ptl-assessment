import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import CreateWalletDialog, { type CreateWalletForm } from './CreateWalletDialog.vue'

describe('CreateWalletDialog', () => {
  it('emits submit with the bound form state', async () => {
    const form: CreateWalletForm = { initialBalance: 50, currency: 'EUR' }
    const wrapper = mount(CreateWalletDialog, {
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
    expect(form).toEqual({ initialBalance: 50, currency: 'EUR' })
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
      props: ['modelValue', 'options', 'fluid'],
      template: '<select />',
    },
  }
}
