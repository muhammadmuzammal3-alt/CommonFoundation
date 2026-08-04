import React, { useState } from "react";
import MapView from "./GoogleMapView/MapView";
import { VIEW_TYPE } from "../../../../../system";
import DetailedView from "./DetailedView/DetailedView";
import CondensedView from "./CondensedView/CondensedView";
import IconBasedView from "./IconBasedView/IconBasedView";

const ConsoleViewType = (props) => {
  const { items, updatedData, handle } = props;

  const [currentViewType, setCurrentViewType] = useState(items.viewTypeId);

  return (
    <>
      {currentViewType === VIEW_TYPE.CONDENSED ? (
        <CondensedView
          console={items}
          updatedData={updatedData}
          currentViewType={currentViewType}
          setCurrentViewType={setCurrentViewType}
          handle={handle}
        />
      ) : currentViewType === VIEW_TYPE.DETAILED ? (
        <DetailedView
          console={items}
          updatedData={updatedData}
          currentViewType={currentViewType}
          setCurrentViewType={setCurrentViewType}
          handle={handle}
        />
      ) : currentViewType === VIEW_TYPE.ICON ? (
        <IconBasedView
          console={items}
          updatedData={updatedData}
          currentViewType={currentViewType}
          setCurrentViewType={setCurrentViewType}
          handle={handle}
        />
      ) : currentViewType === VIEW_TYPE.GOOGLE ? (
        <MapView
          console={items}
          updatedData={updatedData}
          currentViewType={currentViewType}
          setCurrentViewType={setCurrentViewType}
          handle={handle}
        />
      ) : (
        ""
      )}
    </>
  );
};

export default ConsoleViewType;
