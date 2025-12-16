"use client";

import * as React from "react";
import { ChevronDown } from "lucide-react";
import { cn } from "@/lib/utils";
import { CustomDropdown, type DropdownItem } from "./DropDown";
import { Button } from "./Button";

export interface DropdownOption {
  label: React.ReactNode;
  value: string;
}

interface SplitDropdownButtonProps {
  label: string;
  onClick: () => void;
  options: DropdownOption[];
  onSelect: (value: string) => void;
  className?: string;
  variant?:
    | "default"
    | "destructive"
    | "outline"
    | "secondary"
    | "ghost"
    | "link";
  loading?: boolean;
}

export const SplitDropdownButton: React.FC<SplitDropdownButtonProps> = ({
  label,
  onClick,
  options,
  onSelect,
  className,
  loading = false,
}) => {
  const dropdownItems: DropdownItem[] = options.map((opt) => ({
    label: opt.label,
    onClick: () => onSelect(opt.value),
  }));

  return (
    <div
      className={cn(
        "inline-flex items-center justify-center primary-btn before:content-none h-[45px] !px-0 py-1",
        className
      )}
    >
      {/* Main button */}
      <Button
        onClick={onClick}
        className="rounded-none border-0 shadow-none py-0 pr-3 pl-4 h-auto w-full font-bold text-center"
        disabled={loading}
        variant="none"
      >
        {loading ? (
          <div className="flex items-center gap-2">
            {label}
            <span className="btn-spinner"></span>
          </div>
        ) : (
          label
        )}
      </Button>

      {/* Custom dropdown button */}
      <CustomDropdown
        dropdownClassName="rounded-none border-0 shadow-none py-0 px-3 h-auto border-l border-white/40 h-full"
        trigger={<ChevronDown className="h-4 w-4" strokeWidth={3} />}
        items={dropdownItems}
        align="end"
      />
    </div>
  );
};
