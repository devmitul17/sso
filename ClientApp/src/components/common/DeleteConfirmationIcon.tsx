import * as React from "react"
import { cn } from "@/lib/utils"

interface DeleteConfirmationIconProps {
  className?: string
  style?: React.CSSProperties
  iconSize?: number // SVG icon size in px
  borderColor?: string
  onClick?: () => void
}

const DeleteConfirmationIcon: React.FC<DeleteConfirmationIconProps> = ({
  className,
  style,
  iconSize = 22,
  borderColor = "#dc2626",
  onClick,
}) => {
  return (
    <div
      className={cn(
        "rounded-full h-9 w-9 border-2 flex items-center justify-center mx-auto mb-4",
        className
      )}
      style={{ borderColor, ...style }}
      onClick={onClick}
    >
      <svg
        xmlns="http://www.w3.org/2000/svg"
        width={iconSize}
        height={iconSize}
        viewBox="0 0 24 24"
        fill="none"
        className="mx-auto"
      >
        <path
          d="M20 20L4 4.00003M20 4L4.00002 20"
          stroke={borderColor}
          strokeWidth="2"
          strokeLinecap="round"
        />
      </svg>
    </div>
  )
}

export default DeleteConfirmationIcon
