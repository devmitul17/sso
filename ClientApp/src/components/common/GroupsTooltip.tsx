"use client";

import React from "react";
import {
  Tooltip,
  TooltipTrigger,
  TooltipContent,
  TooltipProvider,
} from "@/components/ui/tooltip";
import InfoIcon from "../icons/InfoIcon";

interface GroupItem {
  app: string;
  groups: string[];
}

interface GroupsTooltipProps {
  items: GroupItem[];
}

const GroupsTooltip: React.FC<GroupsTooltipProps> = ({ items }) => {
  if (!items || items.length === 0) {
    return <span className="text-gray-700">-</span>;
  }

  return (
    <div className="flex gap-3">
      {items.map((item) => (
        <TooltipProvider key={item.app}>
          <Tooltip>
            <TooltipTrigger asChild>
              <div className="flex rounded-medium font-medium px-2.5 text-[13px] bg-[#e0e0e0]">
                <span className="cursor-pointer flex gap-2 items-center">
                  {item.app}
                  <InfoIcon />
                </span>
              </div>
            </TooltipTrigger>
            <TooltipContent side="top" sideOffset={8} className="relative">
              {item.groups.length > 0 ? (
                <ul className="list-disc pl-0">
                  {item.groups.map((g) => (
                    <li key={g}>{g}</li>
                  ))}
                </ul>
              ) : (
                <p>No groups assigned</p>
              )}
            </TooltipContent>
          </Tooltip>
        </TooltipProvider>
      ))}
    </div>
  );
};

export default GroupsTooltip;
