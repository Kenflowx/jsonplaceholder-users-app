<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { getDestinations, type DestinationDto } from '@/api/destinations'
import {
  cancelReservation,
  getMyReservations,
  updateReservation,
  type ReservationDto,
} from '@/api/reservations'

const reservations = ref<ReservationDto[]>([])
const destinations = ref<DestinationDto[]>([])
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const message = ref('')

// Estado de edición
const editingId = ref<number | null>(null)
const editDestinationId = ref<number>(0)
const editTravelers = ref(1)
const editTravelDate = ref('')

const now = new Date()
const today = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`
const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' })

const selectedEditDestination = computed(() =>
  destinations.value.find((d) => d.id === editDestinationId.value) ?? null,
)

onMounted(async () => {
  try {
    const [resList, destList] = await Promise.all([getMyReservations(), getDestinations()])
    reservations.value = resList
    destinations.value = destList
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudieron cargar las reservas'
  } finally {
    loading.value = false
  }
})

function startEdit(r: ReservationDto) {
  editingId.value = r.id
  editDestinationId.value = r.destinationId
  editTravelers.value = r.travelers
  editTravelDate.value = r.travelDate
  error.value = ''
  message.value = ''
}

function stopEdit() {
  editingId.value = null
}

async function saveEdit(id: number) {
  error.value = ''
  message.value = ''
  saving.value = true
  try {
    const updated = await updateReservation(id, {
      destinationId: editDestinationId.value,
      travelers: editTravelers.value,
      travelDate: editTravelDate.value,
    })
    reservations.value = reservations.value.map((r) => (r.id === updated.id ? updated : r))
    message.value = `Reserva para ${updated.destinationName} actualizada correctamente.`
    editingId.value = null
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudo actualizar la reserva'
  } finally {
    saving.value = false
  }
}

async function cancel(r: ReservationDto) {
  if (!window.confirm(`¿Seguro que deseas cancelar la reserva a "${r.destinationName}"?`)) return
  error.value = ''
  message.value = ''
  try {
    await cancelReservation(r.id)
    reservations.value = reservations.value.filter((item) => item.id !== r.id)
    if (editingId.value === r.id) editingId.value = null
    message.value = `Reserva a "${r.destinationName}" cancelada correctamente.`
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudo cancelar la reserva'
  }
}
</script>

<template>
  <main class="container">
    <div class="toolbar">
      <h1>Mis Reservas en Kenflow</h1>
      <RouterLink class="btn" to="/">+ Nueva reserva</RouterLink>
    </div>

    <p v-if="error" class="error">{{ error }}</p>
    <p v-if="message" class="success">{{ message }}</p>

    <p v-if="loading" class="muted">Cargando reservas...</p>
    <p v-else-if="reservations.length === 0" class="card empty-state muted">
      Aún no tienes reservas registradas. Ve a Destinos para crear tu primera reserva.
    </p>

    <section v-else class="grid">
      <article v-for="r in reservations" :key="r.id" class="card">
        <template v-if="editingId !== r.id">
          <span class="badge">{{ r.country }}</span>
          <h2>{{ r.destinationName }}</h2>
          <p>Fecha de viaje: <strong>{{ r.travelDate }}</strong></p>
          <p>Viajeros: <strong>{{ r.travelers }}</strong></p>
          <p class="price">Total: <strong>{{ money.format(r.total) }}</strong></p>
          <div class="actions">
            <button class="btn btn-warning btn-sm" type="button" @click="startEdit(r)">Editar</button>
            <button class="btn btn-danger btn-sm" type="button" @click="cancel(r)">Cancelar reserva</button>
          </div>
        </template>

        <form v-else class="edit-form" @submit.prevent="saveEdit(r.id)">
          <h2>Editar reserva</h2>
          <label>
            Destino
            <select v-model.number="editDestinationId" required>
              <option v-for="d in destinations" :key="d.id" :value="d.id">
                {{ d.name }} ({{ d.country }}) - {{ money.format(d.pricePerPerson) }}
              </option>
            </select>
          </label>
          <label>
            Viajeros
            <input v-model.number="editTravelers" type="number" min="1" max="20" required />
          </label>
          <label>
            Fecha de viaje
            <input v-model="editTravelDate" type="date" :min="today" required />
          </label>
          <p v-if="selectedEditDestination" class="muted">
            Nuevo total estimado:
            <strong>{{ money.format(selectedEditDestination.pricePerPerson * (editTravelers || 0)) }}</strong>
          </p>
          <div class="actions">
            <button class="btn btn-sm" type="submit" :disabled="saving">
              {{ saving ? 'Guardando...' : 'Guardar cambios' }}
            </button>
            <button class="btn btn-secondary btn-sm" type="button" @click="stopEdit">Cancelar</button>
          </div>
        </form>
      </article>
    </section>
  </main>
</template>

<style scoped>
.edit-form { display: grid; gap: 0.65rem; }
a.btn { text-decoration: none; display: inline-block; }
</style>
