import { useEffect, useState } from 'react'
import FormularioBase from './FormularioBase'
import { ROLES_DISPONIBLES } from '../../dataPrueba/iniciativas.js'
import { obtenerCompetencias, obtenerDisponibilidades } from '../../api/iniciativasApi'

function FormularioSolicitudIniciativa({ iniciativaId, usuarioSesion, onSolicitudEnviada }) {
    const [formData, setFormData] = useState({
        mensajePresentacion: '',
        competenciaId: '',
        rolDesempenar: ROLES_DISPONIBLES[0],
        disponibilidadId: '',
        detalleDisponibilidad: ''
    })

    const [cargando, setCargando] = useState(false)
    const [error, setError] = useState(null)
    const [competencias, setCompetencias] = useState([])
    const [disponibilidades, setDisponibilidades] = useState([])

    useEffect(() => {
        async function cargarCatalogos() {
            try {
                const [listaCompetencias, listaDisponibilidades] = await Promise.all([
                    obtenerCompetencias(),
                    obtenerDisponibilidades()
                ])
                setCompetencias(listaCompetencias)
                setDisponibilidades(listaDisponibilidades)
            } catch (err) {
                setError(err.message)
            }
        }
        cargarCatalogos()
    }, [])

    const disponibilidadSeleccionada = disponibilidades.find(
        disponibilidad => disponibilidad.disponibilidadId === Number(formData.disponibilidadId)
    )
    const seleccionoOtraDisponibilidad = disponibilidadSeleccionada?.nombre.trim().toLocaleLowerCase() === 'otro'

    const handleChange = (e) => {
        const { name, value } = e.target
        setFormData(prev => ({
            ...prev,
            [name]: value
        }))
    }

    const handleSubmit = async (e) => {
        e.preventDefault()
        setError(null)

        if (!formData.mensajePresentacion.trim()) {
            setError('Por favor escriba un mensaje de presentación.')
            return
        }
        if (!formData.competenciaId || !formData.disponibilidadId) {
            setError('Seleccione una competencia y una disponibilidad.')
            return
        }
        if (seleccionoOtraDisponibilidad && !formData.detalleDisponibilidad.trim()) {
            setError('Escriba los detalles de su disponibilidad.')
            return
        }

        setCargando(true)

        const nuevaSolicitud = {
            iniciativaId: Number(iniciativaId),
            competenciaId: Number(formData.competenciaId),
            disponibilidadId: Number(formData.disponibilidadId),
            detalleDisponibilidad: seleccionoOtraDisponibilidad
                ? formData.detalleDisponibilidad.trim()
                : null,
            mensaje: formData.mensajePresentacion.trim(),
            rol: formData.rolDesempenar
        }

        try {
            if (onSolicitudEnviada) {
                await onSolicitudEnviada(nuevaSolicitud)
            }
        } catch (err) {
            setError(err.message || 'Error al procesar la solicitud.')
        } finally {
            setCargando(false)
        }
    }

    return (
        <FormularioBase
            titulo="Unirse a la Iniciativa"
            subtitulo="Envía tu solicitud al propietario de la iniciativa especificando tu aporte."
            onSubmit={handleSubmit}
            cargando={cargando}
            errorGlobal={error}
            textoBotonSubmit="Enviar Solicitud"
        >
            <div className="mb-3">
                <label className="form-label fw-semibold mb-1">Solicitante</label>
                <input 
                    type="text" 
                    className="form-control form-control-sm campo-deshabilitado" 
                    value={`${usuarioSesion?.nombre ?? ''} ${usuarioSesion?.apellido1 ?? ''} (${usuarioSesion?.email ?? ''})`}
                    disabled 
                />
            </div>

            <div className="mb-3">
                <label htmlFor="mensajePresentacion" className="form-label fw-semibold mb-1">
                    Mensaje de Presentación <span className="text-danger">*</span>
                </label>
                <textarea
                    id="mensajePresentacion"
                    name="mensajePresentacion"
                    rows="3"
                    maxLength={100}
                    className="form-control form-control-sm"
                    placeholder="Explica brevemente por qué deseas unirte y cómo puedes contribuir..."
                    value={formData.mensajePresentacion}
                    onChange={handleChange}
                    required
                />
            </div>

            <div className="row g-3 mb-3">
                <div className="col-12 col-md-6">
                    <label htmlFor="competenciaAportar" className="form-label fw-semibold mb-1">
                        Competencia a aportar
                    </label>
                    <select
                        id="competenciaAportar"
                        name="competenciaId"
                        className="form-select form-select-sm"
                        value={formData.competenciaId}
                        onChange={(e) => setFormData(prev => ({
                            ...prev,
                            competenciaId: e.target.value ? Number(e.target.value) : ''
                        }))}
                        required
                    >
                        <option value="">Seleccione una competencia</option>
                        {competencias.map(comp => (
                            <option key={comp.competenciaId} value={comp.competenciaId}>
                                {comp.nombre}
                            </option>
                        ))}
                    </select>
                </div>

                <div className="col-12 col-md-6">
                    <label htmlFor="rolDesempenar" className="form-label fw-semibold mb-1">
                        Rol a desempeñar <span className="text-danger">*</span>
                    </label>
                    <select
                        id="rolDesempenar"
                        name="rolDesempenar"
                        className="form-select form-select-sm"
                        value={formData.rolDesempenar}
                        onChange={handleChange}
                        required
                    >
                        {ROLES_DISPONIBLES.map((rol, idx) => (
                            <option key={idx} value={rol}>
                                {rol}
                            </option>
                        ))}
                    </select>
                </div>
            </div>

            <div className="mb-3">
                <label htmlFor="disponibilidad" className="form-label fw-semibold mb-1">
                    Disponibilidad de tiempo
                </label>
                <select
                    id="disponibilidad"
                    name="disponibilidadId"
                    className="form-select form-select-sm"
                    value={formData.disponibilidadId}
                    onChange={(e) => setFormData(prev => ({
                        ...prev,
                        disponibilidadId: e.target.value ? Number(e.target.value) : '',
                        detalleDisponibilidad: disponibilidades.find(
                            disponibilidad => disponibilidad.disponibilidadId === Number(e.target.value)
                        )?.nombre.trim().toLocaleLowerCase() === 'otro'
                            ? prev.detalleDisponibilidad
                            : ''
                    }))}
                    required
                >
                    <option value="">Seleccione una disponibilidad</option>
                    {disponibilidades.map(disp => (
                        <option key={disp.disponibilidadId} value={disp.disponibilidadId}>
                            {disp.nombre} — {disp.detalles}
                        </option>
                    ))}
                </select>
            </div>
            {seleccionoOtraDisponibilidad && (
                <div className="mb-3">
                    <label htmlFor="detalleDisponibilidad" className="form-label fw-semibold mb-1">
                        Detalles de disponibilidad <span className="text-danger">*</span>
                    </label>
                    <textarea
                        id="detalleDisponibilidad"
                        name="detalleDisponibilidad"
                        rows="2"
                        maxLength={100}
                        className="form-control form-control-sm"
                        value={formData.detalleDisponibilidad}
                        onChange={handleChange}
                        required
                    />
                </div>
            )}
        </FormularioBase>
    )
}

export default FormularioSolicitudIniciativa