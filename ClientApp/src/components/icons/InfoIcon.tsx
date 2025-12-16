import React from "react";

interface InfoIconProps extends React.SVGProps<SVGSVGElement> {
  className?: string; // optional, allows custom classes
}

const InfoIcon: React.FC<InfoIconProps> = ({ className, ...props }) => (
  <>
    <svg
      xmlns="http://www.w3.org/2000/svg"
      viewBox="0 0 512 512"
      height="16px"
      width="16px"
      className={className}
      {...props}
    >
      <path
        fill="#676767"
        d="M256 48a208 208 0 1 1 0 416 208 208 0 1 1 0-416zm0 464a256 256 0 1 0 0-512 256 256 0 1 0 0 512zM216 336c-13.3 0-24 10.7-24 24s10.7 24 24 24l80 0c13.3 0 24-10.7 24-24s-10.7-24-24-24l-8 0 0-88c0-13.3-10.7-24-24-24l-48 0c-13.3 0-24 10.7-24 24s10.7 24 24 24l24 0 0 64-24 0zm40-144a32 32 0 1 0 0-64 32 32 0 1 0 0 64z"
      />
    </svg>
  </>
);

export default InfoIcon;
