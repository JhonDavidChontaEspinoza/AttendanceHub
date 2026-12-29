"use client"

import { forwardRef, useEffect, useId, useRef, useState, type ComponentPropsWithoutRef } from "react"
import { Camera, ScanLine } from "lucide-react"
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "@/src/shared/ui/dialog"
import { InputGroup, InputGroupAddon, InputGroupButton, InputGroupInput } from "@/src/shared/ui/input-group"

type BarcodeCameraScannerProps = {
  onDetected: (value: string) => void
}

function BarcodeCameraScanner({ onDetected }: BarcodeCameraScannerProps) {
  const scannerElementId = useId().replace(/:/g, "")
  const scannerRef = useRef<{ clear: () => Promise<void> } | null>(null)

  useEffect(() => {
    let isMounted = true

    const bootScanner = async () => {
      const {
        Html5QrcodeScanner,
        Html5QrcodeScanType,
        Html5QrcodeSupportedFormats,
      } = await import("html5-qrcode")

      if (!isMounted) return

      const scanner = new Html5QrcodeScanner(
        scannerElementId,
        {
          fps: 10,
          qrbox: { width: 240, height: 240 },
          videoConstraints: { facingMode: "environment" },
          rememberLastUsedCamera: false,
          supportedScanTypes: [
            Html5QrcodeScanType.SCAN_TYPE_CAMERA,
            Html5QrcodeScanType.SCAN_TYPE_FILE,
          ],
          formatsToSupport: [
            Html5QrcodeSupportedFormats.QR_CODE,
            Html5QrcodeSupportedFormats.CODE_128,
            Html5QrcodeSupportedFormats.CODE_39,
            Html5QrcodeSupportedFormats.EAN_13,
            Html5QrcodeSupportedFormats.EAN_8,
            Html5QrcodeSupportedFormats.UPC_A,
            Html5QrcodeSupportedFormats.UPC_E,
          ],
          showTorchButtonIfSupported: true,
          showZoomSliderIfSupported: true,
          useBarCodeDetectorIfSupported: true,
        },
        false
      )

      scannerRef.current = scanner
      scanner.render(
        (decodedText: string) => {
          onDetected(decodedText.trim())
        },
        () => {
          // Called for non-matching frames; intentional no-op.
        }
      )
    }

    bootScanner().catch((error) => {
      console.error("No se pudo iniciar el escaner", error)
    })

    return () => {
      isMounted = false
      const scanner = scannerRef.current
      scannerRef.current = null
      if (scanner) {
        scanner.clear().catch(() => undefined)
      }
    }
  }, [onDetected, scannerElementId])

  return <div id={scannerElementId} className="w-full" />
}

type BarcodeScannerInputProps = ComponentPropsWithoutRef<typeof InputGroupInput> & {
  onDetected: (value: string) => void
  hintText?: string
}

export const BarcodeScannerField = forwardRef<HTMLInputElement, BarcodeScannerInputProps>(function BarcodeScannerField(
  { onDetected, onKeyDown, hintText, ...props },
  ref
) {
  const [isScannerOpen, setIsScannerOpen] = useState(false)
  const lockRef = useRef(false)
  const inputRef = useRef<HTMLInputElement | null>(null)

  const handleProductDetected = (value: string) => {
    if (!value || lockRef.current) return
    lockRef.current = true

    const input = inputRef.current
    if (input) {
      const valueSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, "value")?.set
      valueSetter?.call(input, value)
      input.dispatchEvent(new Event("input", { bubbles: true }))
    }

    onDetected(value)
    setIsScannerOpen(false)
    setTimeout(() => {
      lockRef.current = false
    }, 300)
  }

  return (
    <div className="space-y-2">
      <InputGroup className="h-10 border bg-background">
        <InputGroupAddon className="text-muted-foreground/80">
          <ScanLine className="size-4" aria-hidden="true" />
        </InputGroupAddon>

        <InputGroupInput
          ref={(element) => {
            inputRef.current = element
            if (typeof ref === "function") {
              ref(element)
            } else if (ref) {
              ref.current = element
            }
          }}
          autoComplete="off"
          onKeyDown={(event) => {
            onKeyDown?.(event)
            if (event.defaultPrevented) return

            if (event.key === "Enter") {
              handleProductDetected(event.currentTarget.value.trim())
            }
          }}
          {...props}
        />

        <InputGroupAddon align="inline-end" className="pr-1.5">
          <InputGroupButton
            type="button"
            variant="outline"
            size="sm"
            className="rounded-xl border-border/70 px-2.5"
            onClick={() => setIsScannerOpen(true)}
            aria-label="Abrir camara para escanear"
          >
            <Camera className="size-3.5" aria-hidden="true" />
            Camara
          </InputGroupButton>
        </InputGroupAddon>
      </InputGroup>

      {hintText ? (
        <p className="text-xs italic text-muted-foreground/90">{hintText}</p>
      ) : null}

      <Dialog open={isScannerOpen} onOpenChange={setIsScannerOpen}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Escanear codigo</DialogTitle>
            <DialogDescription>
              Usa la camara del movil para leer QR o codigo de barras.
            </DialogDescription>
          </DialogHeader>

          <div className="rounded-xl border bg-muted/20 p-2">
            {isScannerOpen ? <BarcodeCameraScanner onDetected={handleProductDetected} /> : null}
          </div>
        </DialogContent>
      </Dialog>
    </div>
  )
})
