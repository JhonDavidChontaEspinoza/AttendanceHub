import * as React from "react"
import { Card, CardContent } from "@/src/shared/ui/card"

export type MobileTableField<T> = {
  label: React.ReactNode
  value: (item: T) => React.ReactNode
}

export type MobileTableProps<T> = {
  data: T[]
  keyExtractor: (item: T) => string | number
  title: (item: T) => React.ReactNode
  subtitle?: (item: T) => React.ReactNode
  idText?: (item: T) => React.ReactNode
  badge?: (item: T) => React.ReactNode
  fields: MobileTableField<T>[]
  actions?: (item: T) => React.ReactNode
  emptyMessage?: string
}

export function MobileTable<T>({
  data,
  keyExtractor,
  title,
  subtitle,
  idText,
  badge,
  fields,
  actions,
  emptyMessage = "No hay datos.",
}: MobileTableProps<T>) {
  if (data.length === 0) {
    return (
      <div className="flex justify-center p-8 text-sm text-muted-foreground border rounded-lg">
        {emptyMessage}
      </div>
    )
  }

  return (
    <div className="grid gap-4">
      {data.map((item) => (
        <Card key={keyExtractor(item)} className="overflow-hidden">
          <CardContent className="p-4 space-y-4">
            <div className="flex justify-between items-start gap-2">
              <div className="space-y-1">
                {idText && (
                  <span className="text-[10px] font-bold tracking-wider text-muted-foreground uppercase block">
                    {idText(item)}
                  </span>
                )}
                <h3 className="font-bold leading-none">{title(item)}</h3>
                {subtitle && (
                  <p className="text-xs text-muted-foreground mt-1.5">{subtitle(item)}</p>
                )}
              </div>
              {badge && badge(item)}
            </div>

            {fields.length > 0 && (
              <div className="grid grid-cols-2 gap-3 rounded-lg bg-muted/40 p-3">
                {fields.map((field, idx) => (
                  <div key={idx} className="space-y-1">
                    <span className="text-[10px] font-bold tracking-wider text-muted-foreground uppercase block">
                      {field.label}
                    </span>
                    <div className="text-sm font-medium">
                      {field.value(item)}
                    </div>
                  </div>
                ))}
              </div>
            )}

            {actions && (
              <div className="flex items-center gap-2 pt-1">
                {actions(item)}
              </div>
            )}
          </CardContent>
        </Card>
      ))}
    </div>
  )
}
