import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import AppPanel from './AppPanel.vue'

describe('AppPanel', () => {
  it('renders heading, tag, and content', () => {
    const wrapper = mount(AppPanel, {
      props: {
        title: 'Wallets',
        tag: '3 total',
        severity: 'info',
      },
      slots: {
        default: '<p>Panel content</p>',
      },
      global: {
        stubs: {
          Tag: {
            props: ['severity', 'value'],
            template: '<span :data-severity="severity">{{ value }}</span>',
          },
        },
      },
    })

    expect(wrapper.get('h2').text()).toBe('Wallets')
    expect(wrapper.get('[data-severity="info"]').text()).toBe('3 total')
    expect(wrapper.text()).toContain('Panel content')
  })
})
