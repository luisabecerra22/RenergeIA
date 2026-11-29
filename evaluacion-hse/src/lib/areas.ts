import type { DataStore } from "./db";
import type { Area } from "./types";

/**
 * Áreas que siempre deben existir. Si faltan en la base de datos se crean
 * al listar (así "Calidad" aparece sin tener que crearla a mano).
 */
export const AREAS_BASE: ReadonlyArray<Pick<Area, "id" | "nombre">> = [
  { id: "hse", nombre: "HSE" },
  { id: "rrhh", nombre: "Recursos Humanos" },
  { id: "calidad", nombre: "Calidad" },
];

/** Convierte un nombre de área en su id (slug): "Gestión Social" → "gestion-social". */
export function slugificarArea(nombre: string): string {
  return nombre
    .normalize("NFD")
    .replace(/[̀-ͯ]/g, "")
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/(^-|-$)/g, "");
}

/** Lista las áreas garantizando que las base existan, ordenadas: base primero y luego alfabético. */
export async function listarAreas(store: DataStore): Promise<Area[]> {
  const areas = await store.listAreas();
  const existentes = new Set(areas.map((a) => a.id));
  for (const base of AREAS_BASE) {
    if (existentes.has(base.id)) continue;
    const nueva: Area = { ...base, creadaEn: new Date().toISOString() };
    await store.saveArea(nueva);
    areas.push(nueva);
  }
  const ordenBase = new Map(AREAS_BASE.map((a, i) => [a.id, i]));
  return areas.sort((a, b) => {
    const ia = ordenBase.get(a.id) ?? 99;
    const ib = ordenBase.get(b.id) ?? 99;
    if (ia !== ib) return ia - ib;
    return a.nombre.localeCompare(b.nombre, "es");
  });
}
