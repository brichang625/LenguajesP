# Prototipo de plataformas 2D

Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: En desarrollo

## Capturas / Demo

Capturas de una ejecución local. Para probar la pantalla final se activó `PlayerVitals.LoseAllHealth()` en una copia temporal del juego.

![Partida en Unity](docs/screenshots/main.png)

![Fin de partida](docs/screenshots/fin.png)

Mueve al personaje con las flechas, salta con W y recoge una moneda. Prueba una caída y comprueba que aparece el panel de fin de partida. Pulsa R para reiniciar.

## Funcionalidad

- [x] Desplazar al personaje por el escenario. [Commit](https://github.com/brichang625/LenguajesP/commit/bc5a55480ab908ed814dcc2b87740a7182539694)
- [x] Sincronizar el salto con la animación. [Commit](https://github.com/brichang625/LenguajesP/commit/f9f68b38d66b4dcea74f12bafdd558d605926ca8)
- [x] Gestionar caídas, fin de partida y reinicio. [Commit](https://github.com/brichang625/LenguajesP/commit/3eacc9eea5e152b623e42ae7130abaee24619548)

## Tecnologías

`C#` | `Unity 6000.6.9f1`

## Ejecución

```bash
git clone https://github.com/brichang625/LenguajesP.git
cd LenguajesP
```

En Unity Hub añade la carpeta clonada y elige el editor 6000.6.9f1. Abre `Assets/Scenes/SampleScene.unity`, pulsa Play y da foco a la ventana Game para probar los controles.

## Métricas de Progreso

| Indicador | Valor |
|---|---:|
| [Commits totales](https://github.com/brichang625/LenguajesP/commits/main/) | 7 |
| [Issues](https://github.com/brichang625/LenguajesP/issues?q=is%3Aissue) / [PRs fusionados](https://github.com/brichang625/LenguajesP/pulls?q=is%3Apr+is%3Amerged) | 0 / 2 |
| Cobertura de pruebas | Sin medir |
| Última actualización | 2026-12-17 |

Rama `main`. Incluye la integración de esta documentación.

## Reflexión y Aprendizajes

- **Habilidades desarrolladas.** Aprendí a separar el movimiento del personaje, la detección de impactos y el estado de la partida en componentes distintos.

- **Qué funcionó bien.** La comprobación de gameOver evita procesar el fin de partida varias veces cuando se producen colisiones seguidas.

- **Qué se podría mejorar.** Probaría caídas desde los extremos del escenario y reinicios consecutivos para verificar que el tiempo y los controles vuelven a funcionar.

- **Conceptos clave aplicados.** Componentes de Unity, manejo de entradas, colisiones, estados y reinicio de escenas.
