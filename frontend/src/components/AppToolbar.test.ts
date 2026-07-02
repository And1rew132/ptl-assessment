import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import AppToolbar from './AppToolbar.vue'

describe('AppToolbar', () => {
  it('emits toolbar actions', async () => {
    const wrapper = mount(AppToolbar, {
      props: {
        syncLoading: false,
      },
      global: {
        stubs: {
          Button: {
            props: ['label'],
            emits: ['click'],
            template: '<button @click="$emit(\'click\')">{{ label }}</button>',
          },
        },
      },
    })

    await wrapper.get('button:nth-of-type(1)').trigger('click')
    await wrapper.get('button:nth-of-type(2)').trigger('click')

    expect(wrapper.emitted('syncRates')).toHaveLength(1)
    expect(wrapper.emitted('createWallet')).toHaveLength(1)
  })
})
