"use client";

import * as React from "react";
import {
  DropdownMenu,
  DropdownMenuTrigger,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
} from "@/components/ui/dropdown-menu";

// Union type: either a separator or a normal dropdown item
export type DropdownItem =
  | { separator: true }
  | {
      label: React.ReactNode;
      icon?: React.ReactNode;
      onClick?: () => void;
      disabled?: boolean;
      danger?: boolean;
    };

interface CustomDropdownProps {
  trigger: React.ReactNode; // button content
  items: DropdownItem[];
  align?: "start" | "center" | "end";
  side?: "top" | "right" | "bottom" | "left";
  className?: string;
  dropdownClassName?: string;
}

export const CustomDropdown: React.FC<CustomDropdownProps> = ({
  trigger,
  items,
  align = "end",
  side = "bottom",
  className,
  dropdownClassName = "",
}) => {
  const [open, setOpen] = React.useState(false);

  const toggleDropdown = () => setOpen((prev) => !prev);

  return (
    <DropdownMenu open={open} onOpenChange={setOpen}>
      {/* Button to open/close the dropdown */}
      <DropdownMenuTrigger asChild>
        <button
          onClick={toggleDropdown}
          className={`cursor-pointer focus:outline-none ${dropdownClassName}`}
        >
          {trigger}
        </button>
      </DropdownMenuTrigger>

      <DropdownMenuContent
        align={align}
        side={side}
        className={`dropdown-content p-0 ${className || ""}`}
      >
        {items.map((item, index) =>
          "separator" in item ? (
            <DropdownMenuSeparator key={`sep-${index}`} />
          ) : (
            <DropdownMenuItem
              key={index}
              onClick={() => {
                item.onClick?.();
                setOpen(false); // close after click
              }}
              disabled={item.disabled}
              className={`flex items-center gap-4 text-black-5000 text-[17px] cursor-pointer transition-all hover:bg-primary-200 px-6 py-3 ${
                item.danger ? "text-red-600 focus:text-red-700" : ""
              }`}
            >
              {item.icon && (
                <span className="h-5 w-5 flex items-center justify-center">
                  {item.icon}
                </span>
              )}
              {item.label}
            </DropdownMenuItem>
          )
        )}
      </DropdownMenuContent>
    </DropdownMenu>
  );
};
