import React from "react";

interface CheckIconProps extends React.SVGProps<SVGSVGElement> {
  className?: string;
  color?: string; // optional prop to override default color
}

const CheckIcon: React.FC<CheckIconProps> = ({
  className,
  color = "green",
  ...props
}) => (
  <svg
    xmlns="http://www.w3.org/2000/svg"
    viewBox="0 0 640 640"
    width="20"
    height="20"
    className={className}
    {...props}
  >
    <path
      d="M320 576C178.6 576 64 461.4 64 320C64 178.6 178.6 64 320 64C461.4 64 576 178.6 576 320C576 461.4 461.4 576 320 576zM457.6 233.6C448.3 224.3 433.1 224.3 423.8 233.6L281.1 376.3L216.2 311.4C206.9 302.1 191.7 302.1 182.4 311.4C173.1 320.7 173.1 335.9 182.4 345.2L264.5 427.3C273.8 436.6 289 436.6 298.3 427.3L457.6 268C466.9 258.7 466.9 243.5 457.6 234.2Z"
      fill={color}
      className="group-hover/button:fill-primary-800"
    />
  </svg>
);

export default CheckIcon;
