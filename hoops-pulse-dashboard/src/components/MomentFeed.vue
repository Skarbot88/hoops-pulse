<script setup lang="ts">
import { MomentType } from '@/types/moment'
import { useMomentsStore } from '@/stores/moments'
const store = useMomentsStore();
function labelFor(type: MomentType): string {
  switch (type) {
    case MomentType.ScoringRun: return '🔥 Scoring Run';
    case MomentType.CloseGameFinalMinutes: return '⏱️ Close Game';
    case MomentType.BuzzerBeater: return '🚨 Buzzer Beater';
    default: return 'Moment';
  }
</script>

<template>

    <div class="moment-feed">  
    <div class="status">
      {{ store.isConnected ? '🟢 Live' : '🔴 Disconnected' }}
    </div>
  <transition-group name="feed" tag="div">
      <div v-for="moment in store.moments" :key="moment.timestamp + moment.gameId" class="moment-card">
        <span class="badge">{{ labelFor(moment.momentType) }}</span>
        <p>{{ moment.description }}</p>
      </div>
    </transition-group>
  </div> 
</template>

<style scoped>
.moment-card {
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 12px;
  margin-bottom: 8px;
}
.badge {
  font-weight: bold;
}
</style>