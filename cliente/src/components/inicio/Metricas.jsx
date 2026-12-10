import { useState, useEffect } from 'react'
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome"
import { faRocket, faUsers, faDiagramProject } from "@fortawesome/free-solid-svg-icons"
import { obtenerIniciativas, obtenerTotalUsuarios } from '../../api/iniciativasApi'

function Metricas() {
    const [totalIniciativas, setTotalIniciativas] = useState(0)
    const [totalUsuarios, setTotalUsuarios] = useState(null)
    const [cargando, setCargando] = useState(true)
    const [error, setError] = useState('')

    useEffect(() => {
        async function cargarMetricas() {
            setCargando(true)
            setError('')

            const resultados = await Promise.allSettled([
                obtenerIniciativas(),
                obtenerTotalUsuarios()
            ])

            const errores = []
            const iniciativas = resultados[0]
            const usuarios = resultados[1]

            if (iniciativas.status === 'fulfilled') {
                setTotalIniciativas(iniciativas.value?.length ?? 0)
            } else {
                errores.push(iniciativas.reason.message || 'No se pudieron cargar las iniciativas.')
            }

            if (usuarios.status === 'fulfilled') {
                setTotalUsuarios(usuarios.value?.totalUsuarios ?? 0)
            } else {
                setTotalUsuarios(null)
                if (usuarios.status === 'rejected') {
                    errores.push(usuarios.reason.message || 'No se pudieron cargar los usuarios.')
                }
            }

            setError(errores.join(' '))
            setCargando(false)
        }

        cargarMetricas()
    }, [])

    return (
        <section className="py-4 bg-white border-bottom">
            <div className="container">
                {error && <div className="alert alert-danger" role="alert">{error}</div>}
                <div className="row text-center g-4">
                    <div className="col-md-4">
                        <div className="p-3">
                            <FontAwesomeIcon icon={faRocket} size="2x" className="mb-2" color="#032057" />
                            <h3 className="fw-bold mb-0" id="statIniciativas">
                                {cargando ? '...' : totalIniciativas}
                            </h3>
                            <p className="text-muted mb-0">Iniciativas Registradas</p>
                        </div>
                    </div>
                    <div className="col-md-4">
                        <div className="p-3 border-start border-end border-md-0">
                            <FontAwesomeIcon icon={faUsers} size="2x" className="mb-2" color="#032057" />
                            <h3 className="fw-bold mb-0">
                                {cargando ? '...' : (totalUsuarios ?? '—')}
                            </h3>
                            <p className="text-muted mb-0">Usuarios Registrados</p>
                        </div>
                    </div>
                    <div className="col-md-4">
                        <div className="p-3">
                            <FontAwesomeIcon icon={faDiagramProject} size="2x" className="mb-2" color="#032057" />
                            <h3 className="fw-bold mb-0">7</h3>
                            <p className="text-muted mb-0">Categorías de Impacto</p>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    )
}

export default Metricas