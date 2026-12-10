const URL_API = import.meta.env.VITE_API_URL

function esObjeto(valor) {
    return valor !== null && typeof valor === 'object' && !Array.isArray(valor)
}

function obtenerDetallesError(cuerpo) {
    if (!esObjeto(cuerpo)) return undefined

    if (esObjeto(cuerpo.error) && esObjeto(cuerpo.error.detalles)) {
        return cuerpo.error.detalles
    }
    if (esObjeto(cuerpo.detalles)) {
        return cuerpo.detalles
    }

    const camposReservados = new Set(['error', 'mensaje', 'message', 'title', 'status', 'codigo', 'code'])
    const detalles = Object.fromEntries(
        Object.entries(cuerpo).filter(([campo]) => !camposReservados.has(campo))
    )
    return Object.keys(detalles).length > 0 ? detalles : undefined
}

function crearErrorApi(cuerpo, respuesta, texto) {
    const errorApi = esObjeto(cuerpo?.error) ? cuerpo.error : cuerpo
    const detalles = obtenerDetallesError(cuerpo)
    const mensajeDetalles = detalles
        ? Object.values(detalles)
            .flatMap(valor => Array.isArray(valor) ? valor : [valor])
            .filter(valor => typeof valor === 'string')
            .join(' ')
        : ''
    const mensaje = errorApi?.mensaje
        || errorApi?.message
        || cuerpo?.mensaje
        || cuerpo?.message
        || cuerpo?.title
        || mensajeDetalles
        || texto
        || `La solicitud falló (HTTP ${respuesta.status}).`
    const error = new Error(mensaje)
    if (detalles) error.detalles = detalles
    return error
}

async function pedir(ruta, metodo = 'GET', datos, requiereAuth = false) {
    const opciones = { method: metodo }
    if (datos !== undefined) {
        opciones.headers = { 'Content-Type': 'application/json' }
        opciones.body = JSON.stringify(datos)
    }

    if (requiereAuth) {
        const usuarioGuardado = localStorage.getItem('usuario_activo')
        const token = usuarioGuardado ? JSON.parse(usuarioGuardado)?.token : null
        if (!token) {
            throw new Error('Debe iniciar sesión para realizar esta acción.')
        }

        opciones.headers = {
            ...opciones.headers,
            Authorization: `Bearer ${token}`
        }
    }

    let respuesta
    try {
        respuesta = await fetch(URL_API + ruta, opciones)
    } catch {
        throw new Error('No se pudo conectar con el API. ¿Está encendido el servidor?')
    }

    if (respuesta.status === 204) {
        return null
    }


    const texto = await respuesta.text()
    let cuerpo = null
    if (texto) {
        try {
            cuerpo = JSON.parse(texto)
        } catch {
            if (!respuesta.ok) {
                throw crearErrorApi(null, respuesta, texto)
            }
            throw new Error('El API devolvió una respuesta que no es JSON válida.')
        }
    }

    if (!respuesta.ok) {
        throw crearErrorApi(cuerpo, respuesta, texto)
    }
    return cuerpo
}


export function obtenerIniciativas() {
    return pedir('/iniciativas')
}

export function obtenerIniciativaId(id) {
    return pedir('/iniciativas/' + id)
}

export function obtenerUsuarios() {
    return pedir('/usuarios', 'GET', undefined, true)
}

export function obtenerUsuarioId(id) {
    return pedir('/usuarios/' + id, 'GET', undefined, true)
}

export function loginApi(credenciales) {
    return pedir('/usuarios/login', 'POST', credenciales)
}

export function obtenerIniciativasPorMiembro(usuarioId) {
    return pedir('/iniciativas/miembro/' + usuarioId)
}

export function obtenerCompetencias() {
    return pedir('/competencias')
}

export function obtenerDisponibilidades() {
    return pedir('/disponibilidades')
}

export function agregarCompetenciaAUsuario(usuarioId, competenciaId, nivel) {
    return pedir(`/usuarios/${usuarioId}/competencias`, 'POST', { competenciaId, nivel }, true)
}

export function crearSolicitud(datosSolicitud) {
    return pedir('/solicitudes', 'POST', datosSolicitud, true)
}

// export function crearIniciativa(datosIniciativa) {
//     return pedir('/iniciativas', 'POST', datosIniciativa)
// }

// iniciativasApi.js

export async function crearIniciativa(nuevaIniciativa) {
    const respuesta = await fetch(`${URL_API}/iniciativas`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(nuevaIniciativa)
    })

    const cuerpo = await respuesta.json()

    if (!respuesta.ok) {
        // Muestra en la consola de la ventana del navegador exactamente qué falló
        console.error("Detalles del error 400 devueltos por el Backend:", cuerpo)
        
        // Si el backend responde con un objeto de errores por campo, los unimos en el mensaje
        const detalleErrores = cuerpo.error?.detalles 
            ? Object.values(cuerpo.error.detalles).join(' ')
            : (cuerpo.error?.mensaje || 'Error al crear la iniciativa')
            
        throw new Error(detalleErrores)
    }

    return cuerpo
}

export function registrarUsuario(datosUsuario) {
    return pedir('/usuarios', 'POST', datosUsuario)
}

export function eliminarIniciativa(id) {
    return pedir(`/iniciativas/${id}`, 'DELETE')
}

export function actualizarIniciativa(id, datos) {
    return pedir(`/iniciativas/${id}`, 'PUT', datos)
}

export function eliminarMiembroIniciativa(id, miembroId) {
    return pedir(`/iniciativas/${id}/miembro/${miembroId}`, 'DELETE')
}

export function obtenerSolicitudesIniciativa(iniciativaId) {
    return pedir(`/solicitudes?iniciativaId=${encodeURIComponent(iniciativaId)}`, 'GET', undefined, true)
}

export function aceptarSolicitudApi(solicitudId) {
    return pedir(`/solicitudes/${solicitudId}/aprobar`, 'PATCH', undefined, true)
}

export function rechazarSolicitudApi(solicitudId) {
    return pedir(`/solicitudes/${solicitudId}/rechazar`, 'PATCH', undefined, true)
}