<script setup lang="ts">
import Tag from 'primevue/tag'
import type { TagProps } from 'primevue/tag'

defineProps<{
  title: string
  tag: string
  severity?: TagProps['severity']
}>()
</script>

<template>
  <div class="panel">
    <div class="panel-heading">
      <h2>{{ title }}</h2>
      <Tag :value="tag" :severity="severity" />
    </div>

    <slot />
  </div>
</template>
