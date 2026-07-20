<script setup lang="ts">
import { onMounted } from 'vue';
import { startSignalRConnection } from './services/signalr';


onMounted(() => {
  startSignalRConnection();
});
</script>

<template>
  <main>
    <h1>Hoops Pulse</h1>
    <MomentFeed />
  </main>
</template>

<style scoped></style>
