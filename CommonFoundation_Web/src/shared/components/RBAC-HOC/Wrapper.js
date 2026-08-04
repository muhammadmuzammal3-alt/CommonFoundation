import React, { useContext } from "react";
import { connect } from "react-redux";
import { GlobalContext } from "../../../system/Context/GlobalState";
import {
  SCREEN_PRIVILIDGES,
  SCREEN_ELEMENT_PRIVILIGES,
  SCREEN_ELEMENT_TYPES,
} from "../../../system/global-enums";

const Protect = (props) => {
  const { screenPriviliges, screenElementPrivilidges } =
    useContext(GlobalContext);

  let childElement = null;

  const isAuthorized = () => {
    if (screenPriviliges === SCREEN_PRIVILIDGES.NONE) {
      return false;
    }
    if (screenPriviliges === SCREEN_PRIVILIDGES.ADMIN) {
      return true;
    }
    if (screenPriviliges === SCREEN_PRIVILIDGES.CUSTOM) {
      const itemPriviliges = screenElementPrivilidges.find(
        (f) => f.elementName === props.itemName
      );

      if (itemPriviliges) {
        if (itemPriviliges.priviliges === SCREEN_ELEMENT_PRIVILIGES.NO_ACCESS) {
          return false;
        }
        if (
          itemPriviliges.priviliges === SCREEN_ELEMENT_PRIVILIGES.FULL_CONTROL
        ) {
          return true;
        }
        if (itemPriviliges.priviliges === SCREEN_ELEMENT_PRIVILIGES.READ_ONLY) {
          if (
            props.itemType === SCREEN_ELEMENT_TYPES.BUTTON ||
            props.itemType === SCREEN_ELEMENT_TYPES.FIELD
          ) {
            childElement = React.Children.map(props.children, (child) => {
              if (React.isValidElement(child)) {
                let propToSet = {
                  disabled: true,
                };

                if (
                  child.props.className &&
                  (child.props.className.indexOf("react-select") !== -1 ||
                    child.props.className.indexOf("basic-multi-select") !== -1)
                ) {
                  propToSet = {
                    isDisabled: true,
                  };
                }
                return React.cloneElement(child, propToSet);
              }
              return child;
            });
            return true;
          }
        }
      }
    }

    return false;
  };
  return <>{isAuthorized() ? childElement || props.children : null}</>;
};

const mapStateToProps = (state) => ({
  permissions: state.user,
  privilidges: state.authentication.privilidges,
});

export default connect(mapStateToProps, null)(React.memo(Protect));
