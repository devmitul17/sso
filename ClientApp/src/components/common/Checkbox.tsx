"use client";

import * as React from "react";
import { Check } from "lucide-react";
import { cn } from "@/lib/utils";

interface CheckboxProps extends React.InputHTMLAttributes<HTMLInputElement> {
  label?: string;
}

const Checkbox = React.forwardRef<HTMLInputElement, CheckboxProps>(
  ({ className, label, ...props }, ref) => {
    return (
      <label className="flex items-center space-x-2 cursor-pointer select-none">
        <span
          className={cn(
            "relative flex h-5 w-5 shrink-0 items-center justify-center rounded border border-gray-300",
            "data-[state=checked]:bg-primary data-[state=checked]:border-primary",
            className
          )}
        >
          <input
            type="checkbox"
            ref={ref}
            className="peer absolute inset-0 cursor-pointer opacity-0"
            {...props}
          />
          <Check className="h-4 w-4 text-white opacity-0 peer-checked:opacity-100 transition" />
        </span>
        {label && <span className="text-sm text-gray-700">{label}</span>}
      </label>
    );
  }
);

Checkbox.displayName = "Checkbox";

export { Checkbox };
