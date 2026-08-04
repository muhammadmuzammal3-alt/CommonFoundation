import React, { Fragment } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";

const ScreenTitle = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type, component = props.componentName) =>
      props.spinnerActions.findIndex((f) => f === component + type),
    // eslint-disable-next-line
    [props.spinnerActions]
  );

  return (
    <Fragment>
      <div className="d-flex">
        <div className="page-title pt-2 mb-0">
          <h3 className="page-title">{t(props.componentTitle)} </h3>
        </div>
        {spinner(props.type) > -1 ? (
          <div className="spinner pl-2">
            <LoadingIcon />
          </div>
        ) : (
          ""
        )}
      </div>
    </Fragment>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
});

// mapping action and store the function via props
export default connect(mapStateToProps)(ScreenTitle);
