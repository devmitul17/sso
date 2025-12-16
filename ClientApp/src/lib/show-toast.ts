import React from "react"
import { toast as shadToast } from "@/hooks/use-toast"
import { X, CheckCircle, AlertTriangle, Info, XCircle } from "lucide-react"
import type { ToastProps } from "@/components/ui/toast"

export type ToastVariant = "success" | "error" | "warning" | "info"

interface ShowToastOptions {
  title?: string
  description?: string
  variant?: ToastVariant
  duration?: number
}

export function showToast({
  title,
  description,
  variant = "info",
  duration = 4000,
}: ShowToastOptions) {
  let styles = ""
  let Icon = Info

  switch (variant) {
    case "success":
      styles = "bg-green-600 text-white"
      Icon = CheckCircle
      break
    case "error":
      styles = "bg-red-600 text-white"
      Icon = XCircle
      break
    case "warning":
      styles = "bg-yellow-500 text-black"
      Icon = AlertTriangle
      break
    case "info":
      styles = "bg-blue-600 text-white"
      Icon = Info
      break
  }

  shadToast({
    duration,
    className: `flex items-center gap-3 rounded-xl px-4 py-3 shadow-lg ${styles}`,
    action: React.createElement(
      "button",
      { className: "ml-2 hover:opacity-80" },
      React.createElement(X, { className: "w-4 h-4" })
    ),
    description: React.createElement(
      "div",
      { className: "flex items-center gap-2" },
      React.createElement(Icon, { className: "w-5 h-5 shrink-0" }),
      React.createElement(
        "div",
        null,
        title ? React.createElement("p", { className: "font-semibold" }, title) : null,
        description
          ? React.createElement("p", { className: "text-sm opacity-90" }, description)
          : null
      )
    ),
  } as ToastProps)
}
