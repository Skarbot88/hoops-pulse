import { ref, computed } from 'vue'
import { defineStore } from 'pinia'
import type { Moment } from '@/types/moment';

export const useMomentsStore = defineStore('moments', () => {
  const moments = ref<Moment[]>([])
  const isConnected = ref(false);
  
  function addMoment(moment: Moment) {
    moments.value.unshift(moment);
  }

  function getMomentsByGameId(gameId: number) {
    return computed(() => moments.value.filter(moment => moment.gameId === gameId));
  }

  function setConnectionStatus(status: boolean) {
    isConnected.value = status;
  }
  return { moments, isConnected, addMoment, setConnectionStatus, getMomentsByGameId }
})
