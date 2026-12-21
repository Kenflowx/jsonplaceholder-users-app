<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import {
  createDestination,
  deleteDestination,
  getDestinations,
  updateDestination,
  type DestinationDto,
  type SaveDestinationDto,
} from '@/api/destinations'
import { createReservation } from '@/api/reservations'

const destinations = ref<DestinationDto[]>([])
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const message = ref('')
const search = ref('')

// Formulario CRUD de destino (crear / editar)
const showEditor = ref(false)
const editingDestinationId = ref<number | null>(null)
const form = ref<SaveDestinationDto>({
  name: '',
  country: '',
  description: '',
  pricePerPerson: 100,
  durationDays: 3,
})

// Formulario rápido de reserva
const reserveTargetId = ref<number | null>(null)
const travelers = ref(1)
const travelDate = ref('')

const now = new Date()
const today = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`
const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' })

const filteredDestinations = computed(() => {
  const term = search.value.trim().toLowerCase()
  if (!term) return destinations.value
  return destinations.value.filter(
    (d) =>
      d.name.toLowerCase().includes(term) ||
      d.country.toLowerCase().includes(term) ||
      d.description.toLowerCase().includes(term),
  )
})

const reserveDestination = computed(() =>
  destinations.value.find((d) => d.id === reserveTargetId.value) ?? null,
)

onMounted(loadDestinations)

async function loadDestinations() {
  loading.value = true
  try {
    destinations.value = await getDestinations()
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudieron cargar los destinos'
  } finally {
    loading.value = false
  }
}

function openCreateForm() {
  editingDestinationId.value = null
  form.value = { name: '', country: '', description: '', pricePerPerson: 100, durationDays: 3 }
  showEditor.value = true
  reserveTargetId.value = null
  error.value = ''
  message.value = ''
}

function openEditForm(destination: DestinationDto) {
  editingDestinationId.value = destination.id
  form.value = {
    name: destination.name,
    country: destination.country,
    description: destination.description,
    pricePerPerson: destination.pricePerPerson,
    durationDays: destination.durationDays,
  }
  showEditor.value = true
  reserveTargetId.value = null
  error.value = ''
  message.value = ''
}

function closeEditor() {
  showEditor.value = false
  editingDestinationId.value = null
}

async function saveDestination() {
  error.value = ''
  message.value = ''
  saving.value = true
  try {
    if (editingDestinationId.value === null) {
      const created = await createDestination(form.value)
      destinations.value = [...destinations.value, created].sort((a, b) => a.name.localeCompare(b.name))
      message.value = `Destino "${created.name}" creado correctamente.`
    } else {
      const updated = await updateDestination(editingDestinationId.value, form.value)
      destinations.value = destinations.value
        .map((d) => (d.id === updated.id ? updated : d))
        .sort((a, b) => a.name.localeCompare(b.name))
      message.value = `Destino "${updated.name}" actualizado correctamente.`
    }
    closeEditor()
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudo guardar el destino'
  } finally {
    saving.value = false
  }
}

async function removeDestination(destination: DestinationDto) {
  if (!window.confirm(`¿Seguro que deseas eliminar el destino "${destination.name}"?`)) return
  error.value = ''
  message.value = ''
  try {
    await deleteDestination(destination.id)
    destinations.value = destinations.value.filter((d) => d.id !== destination.id)
    if (reserveTargetId.value === destination.id) reserveTargetId.value = null
    if (editingDestinationId.value === destination.id) closeEditor()
    message.value = `Destino "${destination.name}" eliminado correctamente.`
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudo eliminar el destino'
  }
}

function openReserveForm(id: number) {
  reserveTargetId.value = id
  travelers.value = 1
  travelDate.value = today
  message.value = ''
  error.value = ''
}

async function reserve() {
  if (reserveTargetId.value === null) return
  error.value = ''
  message.value = ''
  saving.value = true
  try {
    const result = await createReservation({
      destinationId: reserveTargetId.value,
      travelers: travelers.value,
      travelDate: travelDate.value,
    })
    message.value = `¡Reserva exitosa para ${result.destinationName}! Total: ${money.format(result.total)}`
    reserveTargetId.value = null
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'No se pudo crear la reserva'
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <main class="container">
    <div class="toolbar">
      <h1>Destinos Kenflow</h1>
      <div class="toolbar-actions">
        <input
          v-model="search"
          type="search"
          class="search-input"
          placeholder="Buscar por nombre o país..."
          aria-label="Buscar destinos"
        />
        <button class="btn" type="button" @click="openCreateForm">+ Nuevo destino</button>
      </div>
    </div>

    <p v-if="error" class="error">{{ error }}</p>
    <p v-if="message" class="success">{{ message }}</p>

    <section v-if="showEditor" class="card editor-card">
      <h2>{{ editingDestinationId === null ? 'Registrar nuevo destino' : 'Editar destino' }}</h2>
      <form class="form-grid" @submit.prevent="saveDestination">
        <label>
          Nombre
          <input v-model="form.name" type="text" required minlength="2" placeholder="Ej. Puerto Plata" />
        </label>
        <label>
          País
          <input v-model="form.country" type="text" required minlength="2" placeholder="Ej. República Dominicana" />
        </label>
        <label>
          Precio por persona (USD)
          <input v-model.number="form.pricePerPerson" type="number" step="0.01" min="0.01" max="100000" required />
        </label>
        <label>
          Duración (días)
          <input v-model.number="form.durationDays" type="number" min="1" max="365" required />
        </label>
        <label class="form-full">
          Descripción
          <textarea
            v-model="form.description"
            required
            minlength="10"
            placeholder="Describe brevemente el paquete turístico (mínimo 10 caracteres)"
          />
        </label>
        <div class="actions form-full">
          <button class="btn" type="submit" :disabled="saving">
            {{ saving ? 'Guardando...' : editingDestinationId === null ? 'Crear destino' : 'Guardar cambios' }}
          </button>
          <button class="btn btn-secondary" type="button" @click="closeEditor">Cancelar</button>
        </div>
      </form>
    </section>

    <p v-if="loading" class="muted">Cargando destinos...</p>
    <p v-else-if="filteredDestinations.length === 0" class="card empty-state muted">
      No se encontraron destinos que coincidan con tu búsqueda.
    </p>

    <section v-else class="grid">
      <article v-for="d in filteredDestinations" :key="d.id" class="card">
        <span class="badge">{{ d.country }} · {{ d.durationDays }} días</span>
        <h2>{{ d.name }}</h2>
        <p>{{ d.description }}</p>
        <p class="price"><strong>{{ money.format(d.pricePerPerson) }}</strong> por persona</p>

        <template v-if="reserveTargetId !== d.id">
          <div class="actions">
            <button class="btn btn-sm" type="button" @click="openReserveForm(d.id)">Reservar</button>
            <button class="btn btn-warning btn-sm" type="button" @click="openEditForm(d)">Editar</button>
            <button class="btn btn-danger btn-sm" type="button" @click="removeDestination(d)">Eliminar</button>
          </div>
        </template>

        <form v-else class="reserve-form" @submit.prevent="reserve">
          <label>
            Viajeros
            <input v-model.number="travelers" type="number" min="1" max="20" required />
          </label>
          <label>
            Fecha de viaje
            <input v-model="travelDate" type="date" :min="today" required />
          </label>
          <p v-if="reserveDestination" class="muted">
            Total estimado: <strong>{{ money.format(reserveDestination.pricePerPerson * (travelers || 0)) }}</strong>
          </p>
          <div class="actions">
            <button class="btn btn-sm" type="submit" :disabled="saving">Confirmar reserva</button>
            <button class="btn btn-secondary btn-sm" type="button" @click="reserveTargetId = null">Cancelar</button>
          </div>
        </form>
      </article>
    </section>
  </main>
</template>

<style scoped>
.reserve-form { display: grid; gap: 0.65rem; margin-top: 0.5rem; padding-top: 0.75rem; border-top: 1px solid #e2e8f0; }
</style>
