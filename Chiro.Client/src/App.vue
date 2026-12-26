<script setup>
import DatabaseRebuildDialog from "./components/DatabaseRebuildDialog.vue";
</script>

<template>
  <v-app>
    <v-main>
      <router-view></router-view>
    </v-main>
    <DatabaseRebuildDialog />
  </v-app>
</template>

<style></style>
